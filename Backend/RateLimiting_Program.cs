// dotnet add package AspNetCoreRateLimit

builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
app.UseIpRateLimiting();

// In appsettings.json
// {
//   "IpRateLimiting": {
//     "EnableEndpointRateLimiting": true,
//     "GeneralRules": [
//       {
//         "Endpoint": "POST:/api/profile",
//         "Period": "1m",
//         "Limit": 10
//       }
//     ]
//   }
// }