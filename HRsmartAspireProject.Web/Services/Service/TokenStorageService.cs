using Microsoft.AspNetCore.Http;

namespace HRsmartAspireProject.Web.Services.Service
{
    /// <summary>
    /// Scoped service to store access token in memory for the current SignalR connection/circuit
    /// Uses a static dictionary keyed by connection ID to persist token across HTTP requests
    /// </summary>
    public class TokenStorageService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string TokenKey = "__AccessToken";
        
        // Static dictionary to store tokens per connection ID (persists across HTTP requests in same circuit)
        private static readonly Dictionary<string, string?> _connectionTokens = new();
        private static readonly object _lock = new();

        public TokenStorageService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private string? GetConnectionId()
        {
            // Use connection ID which is stable across HTTP requests within the same SignalR circuit
            if (_httpContextAccessor?.HttpContext != null)
            {
                var connectionId = _httpContextAccessor.HttpContext.Connection.Id;
                if (!string.IsNullOrEmpty(connectionId))
                {
                    return connectionId;
                }
                
                // Fallback: use trace identifier (less stable but better than nothing)
                return _httpContextAccessor.HttpContext.TraceIdentifier;
            }
            return null;
        }

        public void SetAccessToken(string? token)
        {
            var connectionId = GetConnectionId();
            
            #if DEBUG
            var instanceHash = GetHashCode();
            var hasHttpContext = _httpContextAccessor?.HttpContext != null;
            Console.WriteLine($"[TokenStorage] SetAccessToken - Instance: {instanceHash}, ConnectionId: {connectionId ?? "NULL"}, HasHttpContext: {hasHttpContext}, Token: {(string.IsNullOrEmpty(token) ? "NULL" : $"LEN:{token.Length}")}");
            #endif
            
            // Store in HttpContext.Items (for current request)
            if (_httpContextAccessor?.HttpContext != null)
            {
                _httpContextAccessor.HttpContext.Items[TokenKey] = token;
            }
            
            // ALSO store in static dictionary keyed by connection ID (persists across requests)
            if (!string.IsNullOrEmpty(connectionId))
            {
                lock (_lock)
                {
                    _connectionTokens[connectionId] = token;
                }
            }
        }

        public string? GetAccessToken()
        {
            var connectionId = GetConnectionId();
            
            #if DEBUG
            var instanceHash = GetHashCode();
            var hasHttpContext = _httpContextAccessor?.HttpContext != null;
            #endif
            
            string? token = null;
            
            // Try HttpContext.Items first (current request)
            if (_httpContextAccessor?.HttpContext != null)
            {
                if (_httpContextAccessor.HttpContext.Items.TryGetValue(TokenKey, out var contextToken) && contextToken is string ctxToken)
                {
                    token = ctxToken;
                }
            }
            
            // If not found in HttpContext, try connection-scoped dictionary (persists across requests)
            if (string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(connectionId))
            {
                lock (_lock)
                {
                    _connectionTokens.TryGetValue(connectionId, out token);
                }
            }
            
            #if DEBUG
            Console.WriteLine($"[TokenStorage] GetAccessToken - Instance: {instanceHash}, ConnectionId: {connectionId ?? "NULL"}, HasHttpContext: {hasHttpContext}, Token: {(string.IsNullOrEmpty(token) ? "NULL" : $"LEN:{token.Length}")}");
            #endif
            
            return token;
        }

        public void ClearToken()
        {
            var connectionId = GetConnectionId();
            
            #if DEBUG
            var instanceHash = GetHashCode();
            var hasHttpContext = _httpContextAccessor?.HttpContext != null;
            Console.WriteLine($"[TokenStorage] ClearToken - Instance: {instanceHash}, ConnectionId: {connectionId ?? "NULL"}, HasHttpContext: {hasHttpContext}");
            #endif
            
            // Clear from HttpContext.Items
            if (_httpContextAccessor?.HttpContext != null)
            {
                _httpContextAccessor.HttpContext.Items.Remove(TokenKey);
            }
            
            // Clear from connection-scoped dictionary
            if (!string.IsNullOrEmpty(connectionId))
            {
                lock (_lock)
                {
                    _connectionTokens.Remove(connectionId);
                }
            }
        }
    }
}

