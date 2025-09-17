using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Net;
using System.Text;
using System.Web;
using TumorDetector.Core.Entities;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    
[HttpGet("ConfirmEmail")]
public async Task<IActionResult> ConfirmEmail(string userId, string token)
{
    if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
        return BadRequest("Invalid email confirmation request");

    var user = await _userManager.FindByIdAsync(userId);
    if (user == null)
        return NotFound("User not found");
        var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
        var result = await _userManager.ConfirmEmailAsync(user,  decodedToken);

       
    if (result.Succeeded)
        return Ok("✅ Email confirmed successfully!");

    var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
    return BadRequest($"❌ Email confirmation failed: {errors}");
}

private string DecodeToken(string encodedToken)
{
    var tokenBytes = WebEncoders.Base64UrlDecode(encodedToken);
    return Encoding.UTF8.GetString(tokenBytes);
}

}
