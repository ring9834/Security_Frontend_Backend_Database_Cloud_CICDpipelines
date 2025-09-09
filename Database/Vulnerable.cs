
public class ProfileController : ControllerBase
{
    // Vulnerable: DO NOT USE
    [HttpGet("api/profiles")]
    public IActionResult GetProfile(string email)
    {
        using (var connection = new SqlConnection("your-connection-string"))
        {
            connection.Open();
            // Vulnerable to SQL injection
            string query = $"SELECT * FROM Profiles WHERE Email = '{email}'";
            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    var profiles = new List<object>();
                    while (reader.Read())
                    {
                        profiles.Add(new { Id = reader["Id"], Email = reader["Email"], Name = reader["Name"] });
                    }
                    return Ok(profiles);
                }
            }
        }
    }

}