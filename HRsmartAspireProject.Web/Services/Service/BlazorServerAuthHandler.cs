using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace HRsmartAspireProject.Web.Services.Service
{
    /// <summary>
    /// Authentication handler for Blazor Server that uses AuthenticationStateProvider.
    /// This bridges the gap between HTTP authentication middleware and Blazor's AuthenticationStateProvider.
    /// </summary>
    public class BlazorServerAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public BlazorServerAuthHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // Get AuthenticationStateProvider from DI
            var authStateProvider = Context.RequestServices.GetService<AuthenticationStateProvider>();
            
            if (authStateProvider == null)
            {
                return AuthenticateResult.NoResult();
            }

            // Get authentication state from the provider
            var authState = await authStateProvider.GetAuthenticationStateAsync();
            
            if (authState?.User?.Identity?.IsAuthenticated == true)
            {
                // Create authentication ticket from the claims principal
                var ticket = new AuthenticationTicket(
                    authState.User,
                    Scheme.Name
                );
                
                return AuthenticateResult.Success(ticket);
            }

            // Not authenticated
            return AuthenticateResult.NoResult();
        }
    }
}

