using BIC_be.Dtos;
using BIC_be.Extensions;
using BIC_be.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BIC_be.Controller;

[Route("[controller]")]
[ApiController]
public class UserController(IUserService userService) : ControllerBase
{
    [Authorize]
    [HttpPost("change-info/{id}")]
    public async Task<IActionResult> ChangeUserInfo(
        string id,
        [FromBody] UserInfoChange userInfoChange,
        CancellationToken ct)
    {
        if (!int.TryParse(id, out var targetUserId))
        {
            return BadRequest("Invalid user ID format.");
        }

        var requesterId = User.GetUserId();
        if (requesterId is null)
        {
            return Unauthorized();
        }

        try
        {
            var updated = await userService.UpdateUserInfoAsync(
                targetUserId,
                userInfoChange,
                requesterId.Value,
                User.IsAdmin(),
                ct);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
