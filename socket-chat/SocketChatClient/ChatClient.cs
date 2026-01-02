using System.Net.Sockets;
using SocketChatCommon;

namespace SocketChatClient
{
    /// <summary>
    /// Chat istemcisinin ana sınıfı
    /// </summary>
    public class ChatClient
    {
        private TcpClient? _tcpClient;
        private NetworkStream? _stream;
        private bool _isConnected;
        private CancellationTokenSource? _cancellationTokenSource;
        private string _username = string.Empty;

        /// <summary>
        /// Bağlantı durumu değiştiğinde tetiklenen olay
        /// </summary>
        public event Action<bool>? ConnectionStatusChanged;

        /// <summary>
        /// Yeni mesaj alındığında tetiklenen olay
        /// </summary>
        public event Action<SocketChatCommon.Message>? MessageReceived;

        /// <summary>
        /// Hata oluştuğunda tetiklenen olay
        /// </summary>
        public event Action<string>? ErrorOccurred;

        /// <summary>
        /// Kullanıcı listesi güncellendiğinde tetiklenen olay
        /// </summary>
        public event Action<List<string>>? UserListUpdated;

        /// <summary>
        /// İstemcinin bağlı olup olmadığını belirtir
        /// </summary>
        public bool IsConnected => _isConnected;

        /// <summary>
        /// Kullanıcı adı
        /// </summary>
        public string Username => _username;

        /// <summary>
        /// Sunucuya bağlanır
        /// </summary>
        /// <param name="serverIP">Sunucu IP adresi</param>
        /// <param name="port">Sunucu portu</param>
        /// <param name="username">Kullanıcı adı</param>
        /// <returns>Bağlantı başarı durumu</returns>
        public async Task<bool> ConnectAsync(string serverIP, int port, string username)
        {
            try
            {
                if (_isConnected)
                {
                    OnError("Zaten bağlısınız.");
                    return false;
                }

                // Giriş verilerini kontrol et
                if (!SecurityHelper.IsValidIPAddress(serverIP))
                {
                    OnError("Geçersiz IP adresi.");
                    return false;
                }

                if (!SecurityHelper.IsValidPort(port))
                {
                    OnError("Geçersiz port numarası.");
                    return false;
                }

                if (!SecurityHelper.IsValidUsername(username))
                {
                    OnError("Geçersiz kullanıcı adı. 2-20 karakter arası, sadece harf, rakam, _ ve - kullanabilirsiniz.");
                    return false;
                }

                _username = username;
                _tcpClient = new TcpClient();
                _cancellationTokenSource = new CancellationTokenSource();

                // Sunucuya bağlan
                await _tcpClient.ConnectAsync(serverIP, port);
                _stream = _tcpClient.GetStream();

                // Bağlantı mesajını gönder
                var connectMessage = new SocketChatCommon.Message(MessageType.UserConnected, username, "");
                bool sent = await NetworkHelper.SendMessageAsync(_stream, connectMessage);
                
                if (!sent)
                {
                    OnError("Sunucuya bağlantı mesajı gönderilemedi.");
                    await DisconnectAsync();
                    return false;
                }

                // İlk yanıtı bekle (sunucu onayı veya hata)
                var response = await NetworkHelper.ReceiveMessageAsync(_stream);
                if (response?.Type == MessageType.SystemMessage && response.Username == "SUNUCU")
                {
                    // Sunucu hata mesajı gönderdi
                    OnError(response.Content);
                    await DisconnectAsync();
                    return false;
                }

                _isConnected = true;
                ConnectionStatusChanged?.Invoke(true);

                // Mesaj dinlemeye başla
                _ = Task.Run(() => ListenForMessagesAsync(_cancellationTokenSource.Token));

                return true;
            }
            catch (Exception ex)
            {
                OnError($"Bağlantı hatası: {ex.Message}");
                await DisconnectAsync();
                return false;
            }
        }

        /// <summary>
        /// Sunucudan bağlantıyı keser
        /// </summary>
        public async Task DisconnectAsync()
        {
            try
            {
                if (_isConnected && _stream != null)
                {
                    // Çıkış mesajını gönder
                    var disconnectMessage = new SocketChatCommon.Message(MessageType.UserDisconnected, _username, "");
                    await NetworkHelper.SendMessageAsync(_stream, disconnectMessage);
                }
            }
            catch
            {
                // Bağlantı zaten kesilmiş olabilir
            }
            finally
            {
                _isConnected = false;
                _cancellationTokenSource?.Cancel();

                try
                {
                    _stream?.Close();
                    _tcpClient?.Close();
                }
                catch
                {
                    // Kapatma hatalarını sessizce yönet
                }

                _stream = null;
                _tcpClient = null;
                _username = string.Empty;

                ConnectionStatusChanged?.Invoke(false);
            }
        }

        /// <summary>
        /// Chat mesajı gönderir
        /// </summary>
        /// <param name="message">Gönderilecek mesaj</param>
        /// <returns>Gönderme başarı durumu</returns>
        public async Task<bool> SendMessageAsync(string message)
        {
            try
            {
                if (!_isConnected || _stream == null)
                {
                    OnError("Sunucuya bağlı değilsiniz.");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(message))
                {
                    OnError("Boş mesaj gönderilemez.");
                    return false;
                }

                // Güvenlik kontrolü
                if (!SecurityHelper.IsValidMessageContent(message))
                {
                    OnError("Mesajınız güvenlik kurallarına uygun değil.");
                    return false;
                }

                // Mesaj içeriğini temizle
                message = SecurityHelper.SanitizeMessageContent(message);

                var chatMessage = new SocketChatCommon.Message(MessageType.ChatMessage, _username, message.Trim());
                bool sent = await NetworkHelper.SendMessageAsync(_stream, chatMessage);

                if (!sent)
                {
                    OnError("Mesaj gönderilemedi.");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                OnError($"Mesaj gönderme hatası: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Sunucudan gelen mesajları dinler
        /// </summary>
        private async Task ListenForMessagesAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (_isConnected && !cancellationToken.IsCancellationRequested && _stream != null)
                {
                    var message = await NetworkHelper.ReceiveMessageAsync(_stream);
                    if (message == null)
                    {
                        // Bağlantı kesildi
                        OnError("Sunucu bağlantısı kesildi.");
                        break;
                    }

                    await ProcessReceivedMessageAsync(message);
                }
            }
            catch (Exception ex)
            {
                if (_isConnected)
                    OnError($"Mesaj dinleme hatası: {ex.Message}");
            }
            finally
            {
                if (_isConnected)
                    await DisconnectAsync();
            }
        }

        /// <summary>
        /// Alınan mesajı işler
        /// </summary>
        private async Task ProcessReceivedMessageAsync(SocketChatCommon.Message message)
        {
            try
            {
                switch (message.Type)
                {
                    case MessageType.ChatMessage:
                    case MessageType.UserConnected:
                    case MessageType.UserDisconnected:
                    case MessageType.SystemMessage:
                        MessageReceived?.Invoke(message);
                        break;

                    case MessageType.UserListUpdate:
                        if (message.UserList != null)
                            UserListUpdated?.Invoke(message.UserList);
                        break;

                    default:
                        // Bilinmeyen mesaj türü
                        break;
                }
            }
            catch (Exception ex)
            {
                OnError($"Mesaj işleme hatası: {ex.Message}");
            }
        }

        /// <summary>
        /// Hata olayını tetikler
        /// </summary>
        private void OnError(string errorMessage)
        {
            ErrorOccurred?.Invoke(errorMessage);
        }

        /// <summary>
        /// Kaynakları temizler
        /// </summary>
        public void Dispose()
        {
            DisconnectAsync().Wait();
            _cancellationTokenSource?.Dispose();
        }
    }
}