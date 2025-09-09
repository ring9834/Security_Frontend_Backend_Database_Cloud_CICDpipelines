using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict; // Prevent cross-site cookie sending
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-Token"; // Expected header for CSRF token
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", builder =>
    {
        builder.WithOrigins("http://example.com")
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials(); // Allow cookies
    });
});

var app = builder.Build();

// Configure middleware
app.UseHsts(); // Enforce HTTPS
app.UseHttpsRedirection();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.UseCors("AllowReactApp");

// CSP middleware
app.Use(async (context, next) =>
{
    var nonce = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
    context.Items["csp-nonce"] = nonce;
    context.Response.Headers.Append("Content-Security-Policy",
        "default-src 'self'; " +
        $"script-src 'self' 'nonce-{nonce}'; " +
        "style-src 'self'; " +
        "connect-src 'self' https://api.example.com; " +
        "object-src 'none'; " +
        "base-uri 'self'; " +
        "report-uri /api/csp-report");
    await next();
});

// CSP violation report endpoint
app.MapPost("/api/csp-report", async context =>
{
    using var reader = new StreamReader(context.Request.Body);
    var report = await reader.ReadToEndAsync();
    Console.WriteLine($"CSP Violation: {report}");
    context.Response.StatusCode = 204;
});

app.MapControllers();
app.Run();