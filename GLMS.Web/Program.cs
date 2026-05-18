using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using GLMS.Web.Data;
using GLMS.Web.Observers;
using GLMS.Web.Repositories;
using GLMS.Web.Repositories.Interfaces;
using GLMS.Web.Services;
using GLMS.Web.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Connection string and operator credentials are read from appsettings.Development.json locally
// and from Azure App Service settings in production. appsettings.json holds placeholders only.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<GlmsDbContext>(options =>
    options.UseSqlServer(connectionString, sql =>
    {
        // Azure SQL on the Basic tier auto-pauses; EnableRetryOnFailure handles wake-up errors.
        sql.EnableRetryOnFailure(
            maxRetryCount: 6,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null);
        sql.CommandTimeout(60);
    }));

// Cookie authentication. Single operator account validated in AccountController.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        // Secure flag is set automatically when the request is HTTPS, so the cookie works on
        // http://localhost in development without sacrificing HTTPS-only delivery in production.
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

builder.Services.AddAuthorization(options =>
{
    // Authenticated by default; controllers/actions opt out with [AllowAnonymous].
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// Repositories
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IContractRepository, ContractRepository>();
builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();

// Services
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IContractService, ContractService>();
builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();
builder.Services.AddScoped<ICurrencyService, CurrencyService>();

// Strategy pattern: the active currency provider is injected via this strategy.
builder.Services.AddHttpClient<ICurrencyStrategy, OpenExchangeStrategy>();
builder.Services.AddScoped<CurrencyConverter>();

// Observer pattern: subject and concrete observers live for the application lifetime.
builder.Services.AddSingleton<ContractSubject>();
builder.Services.AddSingleton<NotificationObserver>();
builder.Services.AddSingleton<AuditLogObserver>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Register observers with the subject after the container is built.
var subject = app.Services.GetRequiredService<ContractSubject>();
subject.Subscribe(app.Services.GetRequiredService<NotificationObserver>());
subject.Subscribe(app.Services.GetRequiredService<AuditLogObserver>());

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
