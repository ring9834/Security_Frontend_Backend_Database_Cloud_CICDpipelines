
// In Azure Portal, create a Key Vault named CsrfSecureVault.
// Add a secret: SqlConnectionString with the value Server=tcp:your-server.database.windows.net,1433;Database=YourDatabase;Authentication=Active Directory Default;.
// Assign the App Service’s managed identity “Key Vault Secrets User” role for the Key Vault.

// Program.cs
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

var builder = WebApplication.CreateBuilder(args);

// Add Key Vault
var keyVaultUri = "https://csrfsecurevault.vault.azure.net/";
// Managed identities eliminate the need for credentials in code.
// Key Vault access is restricted to the App Service’s identity.
var client = new SecretClient(new Uri(keyVaultUri), new DefaultAzureCredential());
builder.Configuration.AddAzureKeyVault(client, new AzureKeyVaultConfigurationOptions());

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration["SqlConnectionString"]));

// Rest of the configuration (authentication, controllers, etc.)