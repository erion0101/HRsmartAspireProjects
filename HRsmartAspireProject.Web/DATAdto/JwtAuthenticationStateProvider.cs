using HRsmartAspireProject.Web.Services.IService;
using HRsmartAspireProject.Web.Services.Service;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Linq;

namespace HRsmartAspireProject.Web.DATAdto
{
    public class JwtAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly TokenStorageService _tokenStorage;
        private static readonly ClaimsPrincipal _anonymous = new ClaimsPrincipal(new ClaimsIdentity());

        public JwtAuthenticationStateProvider(TokenStorageService tokenStorage)
        {
            _tokenStorage = tokenStorage;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var token = _tokenStorage.GetAccessToken();
            
            #if DEBUG
            // DEBUG: Log token status with more details
            Console.WriteLine($"[JwtAuthProvider] GetAuthenticationStateAsync - TokenStorage instance: {_tokenStorage.GetHashCode()}, Token present: {!string.IsNullOrEmpty(token)}, Token length: {token?.Length ?? 0}, Token preview: {(token?.Length > 0 ? token.Substring(0, Math.Min(20, token.Length)) + "..." : "NULL")}");
            System.Diagnostics.Debug.WriteLine($"[JwtAuthProvider] GetAuthenticationStateAsync - TokenStorage instance: {_tokenStorage.GetHashCode()}, Token present: {!string.IsNullOrEmpty(token)}, Token length: {token?.Length ?? 0}, Token preview: {(token?.Length > 0 ? token.Substring(0, Math.Min(20, token.Length)) + "..." : "NULL")}");
            #endif
            
            if (string.IsNullOrEmpty(token))
            {
                return new AuthenticationState(_anonymous);
            }

            try
            {
                var handler = new JwtSecurityTokenHandler();
                
                // Validate token can be read
                if (!handler.CanReadToken(token))
                {
                    return new AuthenticationState(_anonymous);
                }

                var jwtToken = handler.ReadJwtToken(token);

                // Check if token is expired
                if (jwtToken.ValidTo < DateTime.UtcNow)
                {
                    return new AuthenticationState(_anonymous);
                }

                var claims = new List<Claim>();
                var roleClaims = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                
                #if DEBUG
                // DEBUG: Log all claim types to see what we're getting
                Console.WriteLine($"[JwtAuthProvider] All JWT Claims ({jwtToken.Claims.Count()} total):");
                foreach (var claim in jwtToken.Claims)
                {
                    Console.WriteLine($"  Type: '{claim.Type}' | Value: '{claim.Value}'");
                }
                #endif
                
                // Process all claims from the JWT token
                // JWT serializes ClaimTypes.Role as "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
                // but may also appear as "role" in some serializations
                foreach (var claim in jwtToken.Claims)
                {
                    // Handle role claims - check all possible formats
                    // JWT may serialize the full URI or just "role"
                    var claimTypeLower = claim.Type.ToLowerInvariant();
                    
                    // More comprehensive role claim detection
                    // Check for exact matches first, then pattern matches
                    var isRoleClaim = 
                        // Exact matches
                        claim.Type == ClaimTypes.Role ||
                        claim.Type == "role" ||
                        claim.Type == "roles" ||
                        claim.Type == "Role" ||
                        claim.Type == "Roles" ||
                        claim.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" ||
                        // Case-insensitive exact matches
                        claimTypeLower == "role" ||
                        claimTypeLower == "roles" ||
                        // Pattern matches (but exclude things like "email" or "name" that contain "role")
                        (claimTypeLower.EndsWith("/role") && !claimTypeLower.Contains("email") && !claimTypeLower.Contains("name")) ||
                        (claimTypeLower.EndsWith("/roles") && !claimTypeLower.Contains("email") && !claimTypeLower.Contains("name")) ||
                        // Last resort: contains "role" but not in other common claim types
                        (claimTypeLower.Contains("role") && 
                         !claimTypeLower.Contains("email") && 
                         !claimTypeLower.Contains("name") && 
                         !claimTypeLower.Contains("identifier") &&
                         !claimTypeLower.Contains("sub"));

                    if (isRoleClaim && !string.IsNullOrWhiteSpace(claim.Value))
                    {
                        #if DEBUG
                        Console.WriteLine($"[JwtAuthProvider] ✓ FOUND ROLE CLAIM - Type: '{claim.Type}', Value: '{claim.Value}'");
                        #endif
                        // Collect role values (avoid duplicates, case-insensitive)
                        roleClaims.Add(claim.Value.Trim());
                    }
                    else
                    {
                        // Keep other claims as-is
                        claims.Add(claim);
                    }
                }
                
                #if DEBUG
                Console.WriteLine($"[JwtAuthProvider] Total role claims found: {roleClaims.Count}, Roles: [{string.Join(", ", roleClaims)}]");
                #endif
                
                // CRITICAL: Add all role claims using the standard ClaimTypes.Role
                // This ensures AuthorizeView Roles="User" will work correctly
                foreach (var role in roleClaims)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
                
                // Create ClaimsIdentity with authentication type "jwt" to mark it as authenticated
                // CRITICAL: Specify name and role claim types explicitly
                // This ensures IsAuthenticated = true and roles are recognized
                var identity = new ClaimsIdentity(
                    claims, 
                    authenticationType: "jwt",
                    nameType: ClaimTypes.Name,
                    roleType: ClaimTypes.Role
                );
                
                var user = new ClaimsPrincipal(identity);

                return new AuthenticationState(user);
            }
            catch (Exception)
            {
                // If token parsing fails, return anonymous
                return new AuthenticationState(_anonymous);
            }
        }

        public void NotifyUserAuthentication()
        {
            // CRITICAL: Notify with the task directly
            // Blazor will await it internally
            var authStateTask = GetAuthenticationStateAsync();
            NotifyAuthenticationStateChanged(authStateTask);
        }

        public void NotifyUserLogout()
        {
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
        }
    }
}
