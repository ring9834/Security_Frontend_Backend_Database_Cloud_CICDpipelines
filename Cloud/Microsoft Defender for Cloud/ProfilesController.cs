
using Microsoft.Extensions.Logging;

public class ProfilesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProfilesController> _logger;

    public ProfilesController(AppDbContext context, ILogger<ProfilesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile([FromQuery] string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            // Defender for Cloud detects anomalies (e.g., repeated SQL errors) and alerts administrators.
            // Log Analytics helps investigate potential SQL injection attempts.
            _logger.LogWarning("Invalid email parameter received");
            return BadRequest("Email is required");
        }

        _logger.LogInformation("Fetching profile for email: {Email}", email);
        var profiles = await _context.Profiles
            .Where(p => p.Email == email)
            .Select(p => new { p.Id, p.Email, p.Name })
            .ToListAsync();

        return Ok(profiles);
    }
}