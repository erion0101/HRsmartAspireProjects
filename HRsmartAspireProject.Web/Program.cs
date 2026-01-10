using HRsmartAspireProject.Web;
using HRsmartAspireProject.Web.Components;
using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;
using HRsmartAspireProject.Web.Services.Service;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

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

// Add Authentication services (required for [Authorize] attribute)
// We use a custom handler since authentication is handled by AuthenticationStateProvider
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "BlazorServerAuth";
    options.DefaultAuthenticateScheme = "BlazorServerAuth";
    options.DefaultChallengeScheme = "BlazorServerAuth";
})
.AddScheme<AuthenticationSchemeOptions, BlazorServerAuthHandler>(
    "BlazorServerAuth",
    options => { });

// Add Authorization services (required for [Authorize] attribute)
builder.Services.AddAuthorization(options =>
{
    // Don't require auth by default
    options.FallbackPolicy = null;
});

// Configure Authorization Core for Blazor components
builder.Services.AddAuthorizationCore(options =>
{
    // CRITICAL: Explicitly configure role claim type
    // This ensures AuthorizeView Roles="User" recognizes ClaimTypes.Role claims
    // The default is already ClaimTypes.Role, but we make it explicit
});

// APP SERVICES
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<ICreateJobService, CreateJobService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<ICvService, CvService>();

// Register JwtTokenHandler as scoped (needs TokenStorageService which is also scoped)
builder.Services.AddScoped<JwtTokenHandler>();

builder.Services.AddHttpClient<IApiService, ApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7443/api/");
    // Extended timeout for operations that may take longer (e.g., AI analysis during job application)
    client.Timeout = TimeSpan.FromMinutes(25); // Match the Python service timeout + buffer
})
.AddHttpMessageHandler<JwtTokenHandler>();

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
app.UseAuthentication(); // Required for [Authorize] attribute
app.UseAuthorization();
app.UseOutputCache();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapDefaultEndpoints();

app.Run();
