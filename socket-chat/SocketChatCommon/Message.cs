using System.Text.Json;

namespace SocketChatCommon
{
    /// <summary>
    /// Chat uygulamasında gönderilen mesajları temsil eder
    /// </summary>
    public class Message
    {
        /// <summary>
        /// Mesajın türü
        /// </summary>
        public MessageType Type { get; set; }
        
        /// <summary>
        /// Mesajı gönderen kullanıcının adı
        /// </summary>
        public string Username { get; set; } = string.Empty;
        
        /// <summary>
        /// Mesaj içeriği
        /// </summary>
        public string Content { get; set; } = string.Empty;
        
        /// <summary>
        /// Mesajın gönderilme zamanı
        /// </summary>
        public DateTime Timestamp { get; set; }
        
        /// <summary>
        /// Kullanıcı listesi (UserListUpdate mesajları için)
        /// </summary>
        public List<string>? UserList { get; set; }

        public Message()
        {
            Timestamp = DateTime.Now;
        }

        public Message(MessageType type, string username, string content) : this()
        {
            Type = type;
            Username = username;
            Content = content;
        }

        /// <summary>
        /// Mesajı JSON formatına dönüştürür
        /// </summary>
        /// <returns>JSON string</returns>
        public string ToJson()
        {
            return JsonSerializer.Serialize(this);
        }

        /// <summary>
        /// JSON string'den Message objesi oluşturur
        /// </summary>
        /// <param name="json">JSON string</param>
        /// <returns>Message objesi</returns>
        public static Message? FromJson(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<Message>(json);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Mesajın görüntüleme formatını döndürür
        /// </summary>
        /// <returns>Formatlanmış mesaj</returns>
        public string GetDisplayText()
        {
            return Type switch
            {
                MessageType.ChatMessage => $"[{Timestamp:HH:mm:ss}] {Username}: {Content}",
                MessageType.UserConnected => $"[{Timestamp:HH:mm:ss}] {Username} sohbete katıldı.",
                MessageType.UserDisconnected => $"[{Timestamp:HH:mm:ss}] {Username} sohbetten ayrıldı.",
                MessageType.SystemMessage => $"[{Timestamp:HH:mm:ss}] SISTEM: {Content}",
                _ => $"[{Timestamp:HH:mm:ss}] {Content}"
            };
        }
    }
}