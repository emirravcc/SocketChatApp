using System.Net.Sockets;

namespace SocketChatCommon
{
    /// <summary>
    /// Sunucuya bağlı bir istemcinin bilgilerini tutar
    /// </summary>
    public class ClientInfo
    {
        /// <summary>
        /// Benzersiz istemci ID'si
        /// </summary>
        public string Id { get; set; }
        
        /// <summary>
        /// Kullanıcı adı
        /// </summary>
        public string Username { get; set; } = string.Empty;
        
        /// <summary>
        /// TCP istemci bağlantısı
        /// </summary>
        public TcpClient TcpClient { get; set; }
        
        /// <summary>
        /// Ağ akışı
        /// </summary>
        public NetworkStream Stream { get; set; }
        
        /// <summary>
        /// Bağlantı zamanı
        /// </summary>
        public DateTime ConnectedAt { get; set; }
        
        /// <summary>
        /// Son aktivite zamanı
        /// </summary>
        public DateTime LastActivity { get; set; }

        public ClientInfo(TcpClient tcpClient, NetworkStream stream)
        {
            Id = Guid.NewGuid().ToString();
            TcpClient = tcpClient;
            Stream = stream;
            ConnectedAt = DateTime.Now;
            LastActivity = DateTime.Now;
        }

        /// <summary>
        /// İstemci bağlantısının aktif olup olmadığını kontrol eder
        /// </summary>
        /// <returns>Bağlantı durumu</returns>
        public bool IsConnected()
        {
            try
            {
                return TcpClient.Connected && Stream.CanWrite && Stream.CanRead;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Son aktivite zamanını günceller
        /// </summary>
        public void UpdateLastActivity()
        {
            LastActivity = DateTime.Now;
        }

        /// <summary>
        /// İstemci bağlantısını kapatır
        /// </summary>
        public void Disconnect()
        {
            try
            {
                Stream?.Close();
                TcpClient?.Close();
            }
            catch
            {
                // Bağlantı kapatma hatalarını sessizce yönet
            }
        }
    }
}