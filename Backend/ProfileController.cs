// Controllers/ProfileController.cs
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

[ApiController]
[Route("api/[controller]")]
public class ProfileController : ControllerBase
{
    private readonly IAntiforgery _antiforgery;

    public ProfileController(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    [HttpPost]
    [Authorize] // Requires authenticated user
    [ValidateAntiForgeryToken] // Validates CSRF token
    public IActionResult UpdateProfile([FromBody] UpdateProfileModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Simulate profile update (e.g., save to database)
        // In a real app, validate and sanitize input further
        return Ok(new { message = $"Profile updated for {model.Email}" });
    }
}

public class UpdateProfileModel
{
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; }
}