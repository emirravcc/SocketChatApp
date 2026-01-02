using System.Net.Sockets;
using System.Text;

namespace SocketChatCommon
{
    /// <summary>
    /// Ağ iletişimi için yardımcı metodlar
    /// </summary>
    public static class NetworkHelper
    {
        /// <summary>
        /// Varsayılan sunucu portu
        /// </summary>
        public const int DefaultPort = 5000;
        
        /// <summary>
        /// Maksimum mesaj boyutu (bytes)
        /// </summary>
        public const int MaxMessageSize = 4096;

        /// <summary>
        /// NetworkStream üzerinden mesaj gönderir
        /// </summary>
        /// <param name="stream">Ağ akışı</param>
        /// <param name="message">Gönderilecek mesaj</param>
        /// <returns>Başarı durumu</returns>
        public static async Task<bool> SendMessageAsync(NetworkStream stream, Message message)
        {
            try
            {
                if (!stream.CanWrite)
                    return false;

                string json = message.ToJson();
                byte[] data = Encoding.UTF8.GetBytes(json);
                
                // Mesaj boyutunu önce gönder (4 byte)
                byte[] lengthBytes = BitConverter.GetBytes(data.Length);
                await stream.WriteAsync(lengthBytes, 0, 4);
                
                // Sonra mesajı gönder
                await stream.WriteAsync(data, 0, data.Length);
                await stream.FlushAsync();
                
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// NetworkStream üzerinden mesaj alır
        /// </summary>
        /// <param name="stream">Ağ akışı</param>
        /// <returns>Alınan mesaj, null ise hata</returns>
        public static async Task<Message?> ReceiveMessageAsync(NetworkStream stream)
        {
            try
            {
                if (!stream.CanRead)
                    return null;

                // Önce mesaj boyutunu al (4 byte)
                byte[] lengthBytes = new byte[4];
                int bytesRead = 0;
                while (bytesRead < 4)
                {
                    int read = await stream.ReadAsync(lengthBytes, bytesRead, 4 - bytesRead);
                    if (read == 0)
                        return null; // Bağlantı kesildi
                    bytesRead += read;
                }

                int messageLength = BitConverter.ToInt32(lengthBytes, 0);
                
                // Güvenlik kontrolü
                if (messageLength <= 0 || messageLength > MaxMessageSize)
                    return null;

                // Mesajı al
                byte[] messageBytes = new byte[messageLength];
                bytesRead = 0;
                while (bytesRead < messageLength)
                {
                    int read = await stream.ReadAsync(messageBytes, bytesRead, messageLength - bytesRead);
                    if (read == 0)
                        return null; // Bağlantı kesildi
                    bytesRead += read;
                }

                string json = Encoding.UTF8.GetString(messageBytes);
                return Message.FromJson(json);
            }
            catch
            {
                return null;
            }
        }


    }
}