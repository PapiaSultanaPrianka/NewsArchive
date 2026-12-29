using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;

namespace NewsArchive.Auth
{
    public class PasswordResetStore
    {
        public const int MaxAttempts = 5;
        public const int MaxCodesPerWindow = 3;
        public static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(10);
        public static readonly TimeSpan RequestWindow = TimeSpan.FromHours(1);

        private readonly IMemoryCache cache;
        private readonly object gate = new();

        public PasswordResetStore(IMemoryCache cache)
        {
            this.cache = cache;
        }

        private sealed class Entry
        {
            public byte[] CodeHash { get; init; } = Array.Empty<byte>();
            public DateTime ExpiresAt { get; init; }
            public int Attempts { get; set; }
            public bool Used { get; set; }
        }

        private sealed class Counter
        {
            public int Issued { get; set; }
            public int FailedAttempts { get; set; }
        }

        public enum VerifyResult
        {
            Valid,
            Invalid,
            Expired,
            TooManyAttempts,
            NotRequested
        }

        private static byte[] Hash(string code) => SHA256.HashData(Encoding.UTF8.GetBytes(code));

        private Counter CounterFor(int userId)
        {
            return cache.GetOrCreate("PwdReset:Count:" + userId, e =>
            {
                e.AbsoluteExpirationRelativeToNow = RequestWindow;
                return new Counter();
            })!;
        }

        public string? Issue(int userId)
        {
            lock (gate)
            {
                var counter = CounterFor(userId);
                if (counter.Issued >= MaxCodesPerWindow || counter.FailedAttempts >= MaxAttempts * MaxCodesPerWindow) return null;
                counter.Issued++;

                var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString(System.Globalization.CultureInfo.InvariantCulture);
                cache.Set("PwdReset:Code:" + userId, new Entry
                {
                    CodeHash = Hash(code),
                    ExpiresAt = DateTime.UtcNow.Add(CodeLifetime)
                }, CodeLifetime);
                return code;
            }
        }

        public VerifyResult Verify(int userId, string code)
        {
            lock (gate)
            {
                if (!cache.TryGetValue("PwdReset:Code:" + userId, out Entry? entry) || entry == null || entry.Used)
                    return VerifyResult.NotRequested;
                if (DateTime.UtcNow > entry.ExpiresAt)
                    return VerifyResult.Expired;
                if (entry.Attempts >= MaxAttempts)
                    return VerifyResult.TooManyAttempts;

                var candidate = (code ?? string.Empty).Trim();
                if (candidate.Length != 6 || !CryptographicOperations.FixedTimeEquals(entry.CodeHash, Hash(candidate)))
                {
                    entry.Attempts++;
                    CounterFor(userId).FailedAttempts++;
                    if (entry.Attempts >= MaxAttempts) entry.Used = true;
                    return entry.Attempts >= MaxAttempts ? VerifyResult.TooManyAttempts : VerifyResult.Invalid;
                }

                entry.Used = true;
                cache.Remove("PwdReset:Code:" + userId);
                return VerifyResult.Valid;
            }
        }
    }
}
