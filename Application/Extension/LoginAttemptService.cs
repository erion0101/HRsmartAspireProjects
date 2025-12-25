using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Extension
{
    public class LoginAttemptService
    {
        private readonly Dictionary<string, (int Attempts, DateTime LastAttempt)> _attempts = new();

        private const int MaxAttempts = 5;
        private static readonly TimeSpan BlockTime = TimeSpan.FromMinutes(10);

        public bool IsBlocked(string key)
        {
            if (_attempts.TryGetValue(key, out var data))
            {
                if (data.Attempts >= MaxAttempts &&
                    DateTime.UtcNow - data.LastAttempt < BlockTime)
                    return true;
            }
            return false;
        }

        public void AddAttempt(string key)
        {
            if (_attempts.ContainsKey(key))
            {
                var data = _attempts[key];
                _attempts[key] = (data.Attempts + 1, DateTime.UtcNow);
            }
            else
            {
                _attempts[key] = (1, DateTime.UtcNow);
            }
        }

        public void ResetAttempts(string key)
        {
            if (_attempts.ContainsKey(key))
                _attempts.Remove(key);
        }
    }

}
