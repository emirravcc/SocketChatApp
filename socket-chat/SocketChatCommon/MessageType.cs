namespace SocketChatCommon
{
    /// <summary>
    /// Chat uygulamasında kullanılan mesaj türlerini tanımlar
    /// </summary>
    public enum MessageType
    {
        /// <summary>
        /// Kullanıcı bağlantısı
        /// </summary>
        UserConnected,
        
        /// <summary>
        /// Kullanıcı bağlantısı kesildi
        /// </summary>
        UserDisconnected,
        
        /// <summary>
        /// Normal chat mesajı
        /// </summary>
        ChatMessage,
        
        /// <summary>
        /// Sistem mesajı
        /// </summary>
        SystemMessage,
        
        /// <summary>
        /// Kullanıcı listesi güncelleme
        /// </summary>
        UserListUpdate
    }
}