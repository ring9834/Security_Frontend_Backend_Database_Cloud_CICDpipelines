using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class ProfilesController : ControllerBase
{
    private readonly string _connectionString;

    public ProfilesController(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile([FromQuery] string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest("Email is required");
        }

        var profiles = new List<object>();
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            // Parameterized query
            string query = "SELECT * FROM Profiles WHERE Email = @Email";
            using (var command = new SqlCommand(query, connection))
            {
                // Add parameter
                command.Parameters.AddWithValue("@Email", email);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        profiles.Add(new { Id = reader["Id"], Email = reader["Email"], Name = reader["Name"] });
                    }
                }
            }
        }
        return Ok(profiles);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProfile([FromBody] ProfileModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            // Parameterized query for INSERT
            string query = "INSERT INTO Profiles (Email, Name) VALUES (@Email, @Name); SELECT SCOPE_IDENTITY();";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Email", model.Email);
                command.Parameters.AddWithValue("@Name", model.Name);
                var newId = await command.ExecuteScalarAsync();
                return Ok(new { Id = newId, Email = model.Email, Name = model.Name });
            }
        }
    }
}

public class ProfileModel
{
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }
}