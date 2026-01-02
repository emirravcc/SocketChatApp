using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using SocketChatCommon;


namespace SocketChatServer
{
    /// <summary>
    /// Chat sunucusunun ana sınıfı
    /// </summary>
    public class ChatServer
    {
        private TcpListener? _tcpListener;
        private readonly ConcurrentDictionary<string, ClientInfo> _clients;
        private readonly RateLimiter _rateLimiter;
        private readonly ConcurrentDictionary<string, List<string>> _clientMessageHistory;
        private readonly System.Threading.Timer _cleanupTimer;
        private bool _isRunning;
        private CancellationTokenSource? _cancellationTokenSource;
        private const int MaxConnections = 50;

        /// <summary>
        /// Sunucu durumu değiştiğinde tetiklenen olay
        /// </summary>
        public event Action<string>? StatusChanged;

        /// <summary>
        /// Yeni log mesajı geldiğinde tetiklenen olay
        /// </summary>
        public event Action<string>? LogReceived;

        /// <summary>
        /// İstemci listesi güncellendiğinde tetiklenen olay
        /// </summary>
        public event Action<List<string>>? ClientListUpdated;

        /// <summary>
        /// Sunucunun çalışıp çalışmadığını belirtir
        /// </summary>
        public bool IsRunning => _isRunning;

        /// <summary>
        /// Bağlı istemci sayısı
        /// </summary>
        public int ClientCount => _clients.Count;

        public ChatServer()
        {
            _clients = new ConcurrentDictionary<string, ClientInfo>();
            _rateLimiter = new RateLimiter(30); // Dakikada 30 mesaj
            _clientMessageHistory = new ConcurrentDictionary<string, List<string>>();
            
            // Her 5 dakikada bir temizlik yap
            _cleanupTimer = new System.Threading.Timer(PerformCleanup, null, TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));
        }

        /// <summary>
        /// Sunucuyu başlatır
        /// </summary>
        /// <param name="port">Dinlenecek port</param>
        /// <returns>Başlatma başarı durumu</returns>
        public async Task<bool> StartAsync(int port = NetworkHelper.DefaultPort)
        {
            try
            {
                if (_isRunning)
                {
                    LogMessage("Sunucu zaten çalışıyor.");
                    return false;
                }

                _tcpListener = new TcpListener(IPAddress.Any, port);
                _tcpListener.Start();
                _isRunning = true;
                _cancellationTokenSource = new CancellationTokenSource();

                LogMessage($"Sunucu port {port} üzerinde başlatıldı.");
                StatusChanged?.Invoke("Çalışıyor");

                // İstemci bağlantılarını dinlemeye başla
                _ = Task.Run(() => ListenForClientsAsync(_cancellationTokenSource.Token));

                return true;
            }
            catch (Exception ex)
            {
                LogMessage($"Sunucu başlatma hatası: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Sunucuyu durdurur
        /// </summary>
        public async Task StopAsync()
        {
            try
            {
                if (!_isRunning)
                    return;

                _isRunning = false;
                _cancellationTokenSource?.Cancel();

                // Tüm istemcileri bilgilendir ve bağlantıları kapat
                var disconnectMessage = new SocketChatCommon.Message(MessageType.SystemMessage, "SUNUCU", "Sunucu kapatılıyor...");
                await BroadcastMessageAsync(disconnectMessage);

                // Tüm istemci bağlantılarını kapat
                foreach (var client in _clients.Values)
                {
                    client.Disconnect();
                }
                _clients.Clear();

                _tcpListener?.Stop();
                _tcpListener = null;

                LogMessage("Sunucu durduruldu.");
                StatusChanged?.Invoke("Durduruldu");
                ClientListUpdated?.Invoke(new List<string>());
            }
            catch (Exception ex)
            {
                LogMessage($"Sunucu durdurma hatası: {ex.Message}");
            }
        }

        /// <summary>
        /// Yeni istemci bağlantılarını dinler
        /// </summary>
        private async Task ListenForClientsAsync(CancellationToken cancellationToken)
        {
            while (_isRunning && !cancellationToken.IsCancellationRequested)
            {
                try
                {
                    if (_tcpListener == null)
                        break;

                    var tcpClient = await _tcpListener.AcceptTcpClientAsync();
                    LogMessage($"Yeni bağlantı: {tcpClient.Client.RemoteEndPoint}");

                    // Bağlantı sayısı kontrolü
                    if (!SecurityHelper.IsConnectionCountSafe(_clients.Count, MaxConnections))
                    {
                        LogMessage($"Maksimum bağlantı sayısına ulaşıldı. Bağlantı reddedildi: {tcpClient.Client.RemoteEndPoint}");
                        tcpClient.Close();
                        continue;
                    }

                    // Her istemci için ayrı task başlat
                    _ = Task.Run(() => HandleClientAsync(tcpClient, cancellationToken));
                }
                catch (ObjectDisposedException)
                {
                    // Sunucu kapatılırken normal
                    break;
                }
                catch (Exception ex)
                {
                    if (_isRunning)
                        LogMessage($"İstemci kabul etme hatası: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Tek bir istemciyi yönetir
        /// </summary>
        private async Task HandleClientAsync(TcpClient tcpClient, CancellationToken cancellationToken)
        {
            NetworkStream? stream = null;
            ClientInfo? clientInfo = null;

            try
            {
                stream = tcpClient.GetStream();
                clientInfo = new ClientInfo(tcpClient, stream);

                // İlk mesajı bekle (kullanıcı adı)
                var firstMessage = await NetworkHelper.ReceiveMessageAsync(stream);
                if (firstMessage == null || firstMessage.Type != MessageType.UserConnected)
                {
                    LogMessage("Geçersiz bağlantı girişimi.");
                    return;
                }

                // Kullanıcı adını kontrol et
                if (!SecurityHelper.IsValidUsername(firstMessage.Username))
                {
                    var errorMessage = new SocketChatCommon.Message(MessageType.SystemMessage, "SUNUCU", "Geçersiz kullanıcı adı.");
                    await NetworkHelper.SendMessageAsync(stream, errorMessage);
                    return;
                }

                // Kullanıcı adının benzersiz olup olmadığını kontrol et
                if (_clients.Values.Any(c => c.Username.Equals(firstMessage.Username, StringComparison.OrdinalIgnoreCase)))
                {
                    var errorMessage = new SocketChatCommon.Message(MessageType.SystemMessage, "SUNUCU", "Bu kullanıcı adı zaten kullanılıyor.");
                    await NetworkHelper.SendMessageAsync(stream, errorMessage);
                    return;
                }

                // İstemciyi kaydet
                clientInfo.Username = firstMessage.Username;
                _clients.TryAdd(clientInfo.Id, clientInfo);

                LogMessage($"{clientInfo.Username} sohbete katıldı.");

                // Diğer istemcilere bildir
                var joinMessage = new SocketChatCommon.Message(MessageType.UserConnected, clientInfo.Username, "");
                await BroadcastMessageAsync(joinMessage, clientInfo.Id);

                // Kullanıcı listesini güncelle
                await UpdateClientListAsync();

                // İstemciden gelen mesajları dinle
                while (_isRunning && !cancellationToken.IsCancellationRequested && clientInfo.IsConnected())
                {
                    var message = await NetworkHelper.ReceiveMessageAsync(stream);
                    if (message == null)
                        break;

                    clientInfo.UpdateLastActivity();
                    await ProcessMessageAsync(message, clientInfo);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"İstemci yönetim hatası: {ex.Message}");
            }
            finally
            {
                // İstemciyi temizle
                if (clientInfo != null)
                {
                    _clients.TryRemove(clientInfo.Id, out _);
                    
                    if (!string.IsNullOrEmpty(clientInfo.Username))
                    {
                        LogMessage($"{clientInfo.Username} sohbetten ayrıldı.");
                        
                        // Diğer istemcilere bildir
                        var leaveMessage = new SocketChatCommon.Message(MessageType.UserDisconnected, clientInfo.Username, "");
                        await BroadcastMessageAsync(leaveMessage);
                        
                        // Kullanıcı listesini güncelle
                        await UpdateClientListAsync();
                    }

                    clientInfo.Disconnect();
                }
            }
        }

        /// <summary>
        /// İstemciden gelen mesajı işler
        /// </summary>
        private async Task ProcessMessageAsync(SocketChatCommon.Message message, ClientInfo sender)
        {
            try
            {
                switch (message.Type)
                {
                    case MessageType.ChatMessage:
                        // Rate limiting kontrolü
                        if (!_rateLimiter.IsAllowed(sender.Id))
                        {
                            var rateLimitMessage = new SocketChatCommon.Message(MessageType.SystemMessage, "SUNUCU", 
                                "Çok hızlı mesaj gönderiyorsunuz. Lütfen bekleyin.");
                            await NetworkHelper.SendMessageAsync(sender.Stream, rateLimitMessage);
                            LogMessage($"{sender.Username} rate limit aşıldı.");
                            return;
                        }

                        // Mesaj içeriği güvenlik kontrolü
                        if (!SecurityHelper.IsValidMessageContent(message.Content))
                        {
                            var securityMessage = new SocketChatCommon.Message(MessageType.SystemMessage, "SUNUCU", 
                                "Mesajınız güvenlik kurallarına uygun değil.");
                            await NetworkHelper.SendMessageAsync(sender.Stream, securityMessage);
                            LogMessage($"{sender.Username} güvenlik kurallarına aykırı mesaj gönderdi.");
                            return;
                        }

                        // Spam kontrolü
                        if (IsSpamMessage(sender.Id, message.Content))
                        {
                            var spamMessage = new SocketChatCommon.Message(MessageType.SystemMessage, "SUNUCU", 
                                "Spam mesaj tespit edildi. Lütfen farklı mesajlar gönderin.");
                            await NetworkHelper.SendMessageAsync(sender.Stream, spamMessage);
                            LogMessage($"{sender.Username} spam mesaj gönderdi.");
                            return;
                        }

                        // Mesaj içeriğini temizle
                        message.Content = SecurityHelper.SanitizeMessageContent(message.Content);
                        
                        // Chat mesajını tüm istemcilere gönder
                        message.Username = sender.Username; // Güvenlik için username'i sunucu tarafında set et
                        await BroadcastMessageAsync(message);
                        LogMessage($"{sender.Username}: {message.Content}");
                        
                        // Mesaj geçmişine ekle
                        AddToMessageHistory(sender.Id, message.Content);
                        break;

                    case MessageType.UserDisconnected:
                        // İstemci çıkış yapmak istiyor
                        LogMessage($"{sender.Username} bağlantıyı sonlandırdı.");
                        break;

                    default:
                        LogMessage($"Bilinmeyen mesaj türü: {message.Type}");
                        break;
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Mesaj işleme hatası: {ex.Message}");
            }
        }

        /// <summary>
        /// Mesajı tüm bağlı istemcilere gönderir
        /// </summary>
        private async Task BroadcastMessageAsync(SocketChatCommon.Message message, string? excludeClientId = null)
        {
            var tasks = new List<Task>();

            foreach (var client in _clients.Values)
            {
                if (client.Id == excludeClientId)
                    continue;

                if (!client.IsConnected())
                    continue;

                tasks.Add(NetworkHelper.SendMessageAsync(client.Stream, message));
            }

            await Task.WhenAll(tasks);
        }

        /// <summary>
        /// Kullanıcı listesini tüm istemcilere gönderir
        /// </summary>
        private async Task UpdateClientListAsync()
        {
            var usernames = _clients.Values.Select(c => c.Username).ToList();
            ClientListUpdated?.Invoke(usernames);

            var listMessage = new SocketChatCommon.Message(MessageType.UserListUpdate, "SUNUCU", "")
            {
                UserList = usernames
            };

            await BroadcastMessageAsync(listMessage);
        }

        /// <summary>
        /// Log mesajı gönderir
        /// </summary>
        private void LogMessage(string message)
        {
            var logEntry = $"[{DateTime.Now:HH:mm:ss}] {message}";
            LogReceived?.Invoke(logEntry);
        }

        /// <summary>
        /// Spam mesaj kontrolü yapar
        /// </summary>
        private bool IsSpamMessage(string clientId, string content)
        {
            if (!_clientMessageHistory.TryGetValue(clientId, out var history))
                return false;

            return SecurityHelper.IsSpamMessage(content, history);
        }

        /// <summary>
        /// İstemci mesaj geçmişine ekler
        /// </summary>
        private void AddToMessageHistory(string clientId, string content)
        {
            _clientMessageHistory.AddOrUpdate(clientId,
                (key) => new List<string> { content },
                (key, existingHistory) =>
                {
                    existingHistory.Add(content);
                    // Son 10 mesajı tut
                    if (existingHistory.Count > 10)
                        existingHistory.RemoveAt(0);
                    return existingHistory;
                });
        }

        /// <summary>
        /// Periyodik temizlik işlemi
        /// </summary>
        private void PerformCleanup(object? state)
        {
            try
            {
                // Rate limiter temizliği
                _rateLimiter.CleanupOldData();

                // Bağlantısı kesilmiş istemcileri temizle
                var disconnectedClients = _clients.Values
                    .Where(c => !c.IsConnected())
                    .ToList();

                foreach (var client in disconnectedClients)
                {
                    _clients.TryRemove(client.Id, out _);
                    _clientMessageHistory.TryRemove(client.Id, out _);
                    _rateLimiter.RemoveClient(client.Id);
                }

                if (disconnectedClients.Any())
                {
                    LogMessage($"{disconnectedClients.Count} bağlantısı kesilmiş istemci temizlendi.");
                    _ = Task.Run(UpdateClientListAsync);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Temizlik işlemi hatası: {ex.Message}");
            }
        }

        /// <summary>
        /// Kaynakları temizler
        /// </summary>
        public void Dispose()
        {
            StopAsync().Wait();
            _cancellationTokenSource?.Dispose();
            _cleanupTimer?.Dispose();
        }
    }
}