using HRsmartAspireProject.Web;
using HRsmartAspireProject.Web.Components;
using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;
using HRsmartAspireProject.Web.Services.Service;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddRedisOutputCache("cache");

builder.Services.AddHttpContextAccessor();

// 🔐 AUTHENTICATION & AUTHORIZATION – MEMORY-BASED JWT
// CRITICAL: Register TokenStorageService as scoped (per SignalR connection)
// This ensures token is shared between AuthService and JwtAuthenticationStateProvider
builder.Services.AddScoped<TokenStorageService>();

// Register AuthenticationStateProvider
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(
    sp => sp.GetRequiredService<JwtAuthenticationStateProvider>());

// Configure Authorization with explicit role claim type
builder.Services.AddAuthorizationCore(options =>
{
    // Don't require auth by default
    options.FallbackPolicy = null;
    
    // CRITICAL: Explicitly configure role claim type
    // This ensures AuthorizeView Roles="User" recognizes ClaimTypes.Role claims
    // The default is already ClaimTypes.Role, but we make it explicit
});

// APP SERVICES
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddHttpClient<IApiService, ApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7443/api/");
});

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddAntiforgery();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseAntiforgery();
app.UseAuthorization(); // optional but OK
app.UseOutputCache();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapDefaultEndpoints();

app.Run();
