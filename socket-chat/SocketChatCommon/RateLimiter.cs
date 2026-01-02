using System.Collections.Concurrent;

namespace SocketChatCommon
{
    /// <summary>
    /// Rate limiting işlevselliği sağlayan sınıf
    /// </summary>
    public class RateLimiter
    {
        private readonly ConcurrentDictionary<string, Queue<DateTime>> _clientRequests;
        private readonly int _maxRequestsPerMinute;
        private readonly TimeSpan _timeWindow;

        /// <summary>
        /// RateLimiter constructor
        /// </summary>
        /// <param name="maxRequestsPerMinute">Dakika başına maksimum istek sayısı</param>
        public RateLimiter(int maxRequestsPerMinute = 30)
        {
            _clientRequests = new ConcurrentDictionary<string, Queue<DateTime>>();
            _maxRequestsPerMinute = maxRequestsPerMinute;
            _timeWindow = TimeSpan.FromMinutes(1);
        }

        /// <summary>
        /// İstemcinin rate limit'ini kontrol eder
        /// </summary>
        /// <param name="clientId">İstemci kimliği</param>
        /// <returns>İstek yapılabilir mi</returns>
        public bool IsAllowed(string clientId)
        {
            if (string.IsNullOrEmpty(clientId))
                return false;

            var now = DateTime.UtcNow;
            var requests = _clientRequests.GetOrAdd(clientId, _ => new Queue<DateTime>());

            lock (requests)
            {
                // Eski istekleri temizle
                while (requests.Count > 0 && now - requests.Peek() > _timeWindow)
                {
                    requests.Dequeue();
                }

                // Rate limit kontrolü
                if (requests.Count >= _maxRequestsPerMinute)
                {
                    return false;
                }

                // Yeni isteği ekle
                requests.Enqueue(now);
                return true;
            }
        }

        /// <summary>
        /// İstemcinin kalan istek sayısını döndürür
        /// </summary>
        /// <param name="clientId">İstemci kimliği</param>
        /// <returns>Kalan istek sayısı</returns>
        public int GetRemainingRequests(string clientId)
        {
            if (string.IsNullOrEmpty(clientId))
                return 0;

            if (!_clientRequests.TryGetValue(clientId, out var requests))
                return _maxRequestsPerMinute;

            lock (requests)
            {
                var now = DateTime.UtcNow;
                
                // Eski istekleri temizle
                while (requests.Count > 0 && now - requests.Peek() > _timeWindow)
                {
                    requests.Dequeue();
                }

                return Math.Max(0, _maxRequestsPerMinute - requests.Count);
            }
        }

        /// <summary>
        /// İstemci verilerini temizler
        /// </summary>
        /// <param name="clientId">İstemci kimliği</param>
        public void RemoveClient(string clientId)
        {
            if (!string.IsNullOrEmpty(clientId))
            {
                _clientRequests.TryRemove(clientId, out _);
            }
        }

        /// <summary>
        /// Eski verileri temizler
        /// </summary>
        public void CleanupOldData()
        {
            var now = DateTime.UtcNow;
            var keysToRemove = new List<string>();

            foreach (var kvp in _clientRequests)
            {
                var requests = kvp.Value;
                lock (requests)
                {
                    // Eski istekleri temizle
                    while (requests.Count > 0 && now - requests.Peek() > _timeWindow)
                    {
                        requests.Dequeue();
                    }

                    // Eğer hiç istek kalmadıysa, istemciyi kaldır
                    if (requests.Count == 0)
                    {
                        keysToRemove.Add(kvp.Key);
                    }
                }
            }

            // Boş istemcileri kaldır
            foreach (var key in keysToRemove)
            {
                _clientRequests.TryRemove(key, out _);
            }
        }
    }
}