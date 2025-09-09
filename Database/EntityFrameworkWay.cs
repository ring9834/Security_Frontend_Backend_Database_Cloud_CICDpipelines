// EF Core translates LINQ queries (Where(p => p.Email == email)) into parameterized SQL queries

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class ProfilesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProfilesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile([FromQuery] string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest("Email is required");
        }

        var profiles = await _context.Profiles
            .Where(p => p.Email == email)
            .Select(p => new { p.Id, p.Email, p.Name })
            .ToListAsync();

        return Ok(profiles);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProfile([FromBody] ProfileModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var profile = new Profile
        {
            Email = model.Email,
            Name = model.Name
        };

        _context.Profiles.Add(profile);
        await _context.SaveChangesAsync();
        return Ok(new { Id = profile.Id, Email = profile.Email, Name = profile.Name });
    }
}

// Data model
public class Profile
{
    public int Id { get; set; }

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }
}

// DbContext
public class AppDbContext : DbContext
{
    public DbSet<Profile> Profiles { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}

// Input model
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