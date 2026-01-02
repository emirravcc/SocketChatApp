using System.Text.RegularExpressions;

namespace SocketChatCommon
{
    /// <summary>
    /// Güvenlik kontrolleri için yardımcı sınıf
    /// </summary>
    public static class SecurityHelper
    {
        private static readonly Regex _usernameRegex = new Regex(@"^[a-zA-Z0-9_-]{2,20}$", RegexOptions.Compiled);
        private static readonly Regex _messageContentRegex = new Regex(@"^[^\x00-\x08\x0B\x0C\x0E-\x1F\x7F]*$", RegexOptions.Compiled);
        
        // Yasaklı kelimeler listesi
        private static readonly HashSet<string> _bannedWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "admin", "administrator", "root", "system", "server", "sunucu", "sistem", "yönetici"
        };

        /// <summary>
        /// Kullanıcı adının güvenli olup olmadığını kontrol eder
        /// </summary>
        /// <param name="username">Kullanıcı adı</param>
        /// <returns>Güvenli ise true</returns>
        public static bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            // Uzunluk ve karakter kontrolü
            if (!_usernameRegex.IsMatch(username))
                return false;

            // Yasaklı kelime kontrolü
            if (_bannedWords.Contains(username))
                return false;

            // Sadece rakam kontrolü
            if (username.All(char.IsDigit))
                return false;

            return true;
        }

        /// <summary>
        /// Mesaj içeriğinin güvenli olup olmadığını kontrol eder
        /// </summary>
        /// <param name="content">Mesaj içeriği</param>
        /// <returns>Güvenli ise true</returns>
        public static bool IsValidMessageContent(string content)
        {
            if (string.IsNullOrEmpty(content))
                return false;

            // Maksimum uzunluk kontrolü
            if (content.Length > 500)
                return false;

            // Kontrol karakterleri kontrolü
            if (!_messageContentRegex.IsMatch(content))
                return false;

            // Çok fazla tekrar eden karakter kontrolü
            if (HasExcessiveRepeatingCharacters(content))
                return false;

            return true;
        }

        /// <summary>
        /// IP adresinin güvenli olup olmadığını kontrol eder
        /// </summary>
        /// <param name="ipAddress">IP adresi</param>
        /// <returns>Güvenli ise true</returns>
        public static bool IsValidIPAddress(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                return false;

            // IPv4 formatı kontrolü
            if (System.Net.IPAddress.TryParse(ipAddress, out var ip))
            {
                // Loopback ve private IP'lere izin ver
                return true;
            }

            // Hostname kontrolü (basit)
            if (ipAddress.Equals("localhost", StringComparison.OrdinalIgnoreCase))
                return true;

            return false;
        }

        /// <summary>
        /// Port numarasının güvenli olup olmadığını kontrol eder
        /// </summary>
        /// <param name="port">Port numarası</param>
        /// <returns>Güvenli ise true</returns>
        public static bool IsValidPort(int port)
        {
            // Well-known portları ve çok yüksek portları engelle
            return port >= 1024 && port <= 65535;
        }

        /// <summary>
        /// Mesajda aşırı tekrar eden karakterler olup olmadığını kontrol eder
        /// </summary>
        /// <param name="content">Mesaj içeriği</param>
        /// <returns>Aşırı tekrar varsa true</returns>
        private static bool HasExcessiveRepeatingCharacters(string content)
        {
            if (content.Length < 10)
                return false;

            int consecutiveCount = 1;
            char previousChar = content[0];

            for (int i = 1; i < content.Length; i++)
            {
                if (content[i] == previousChar)
                {
                    consecutiveCount++;
                    if (consecutiveCount > 10) // 10'dan fazla aynı karakter
                        return true;
                }
                else
                {
                    consecutiveCount = 1;
                    previousChar = content[i];
                }
            }

            return false;
        }

        /// <summary>
        /// Mesajın spam olup olmadığını kontrol eder
        /// </summary>
        /// <param name="content">Mesaj içeriği</param>
        /// <param name="previousMessages">Önceki mesajlar</param>
        /// <returns>Spam ise true</returns>
        public static bool IsSpamMessage(string content, IEnumerable<string> previousMessages)
        {
            if (string.IsNullOrEmpty(content))
                return true;

            // Aynı mesajın tekrarı kontrolü
            var recentMessages = previousMessages.TakeLast(5);
            int duplicateCount = recentMessages.Count(msg => 
                string.Equals(msg, content, StringComparison.OrdinalIgnoreCase));

            return duplicateCount >= 3; // 3 kez aynı mesaj spam sayılır
        }

        /// <summary>
        /// Mesaj içeriğini temizler (zararlı karakterleri kaldırır)
        /// </summary>
        /// <param name="content">Mesaj içeriği</param>
        /// <returns>Temizlenmiş mesaj</returns>
        public static string SanitizeMessageContent(string content)
        {
            if (string.IsNullOrEmpty(content))
                return string.Empty;

            // Başlangıç ve bitiş boşluklarını kaldır
            content = content.Trim();

            // Çoklu boşlukları tek boşluğa çevir
            content = Regex.Replace(content, @"\s+", " ");

            // Maksimum uzunluğu kontrol et
            if (content.Length > 500)
                content = content.Substring(0, 500);

            return content;
        }

        /// <summary>
        /// Bağlantı sayısının güvenli olup olmadığını kontrol eder
        /// </summary>
        /// <param name="currentConnections">Mevcut bağlantı sayısı</param>
        /// <param name="maxConnections">Maksimum bağlantı sayısı</param>
        /// <returns>Güvenli ise true</returns>
        public static bool IsConnectionCountSafe(int currentConnections, int maxConnections = 100)
        {
            return currentConnections < maxConnections;
        }
    }
}