using System.Security.Claims;
using Logic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
[Route("cabinet")]
public sealed class CabinetController : Controller
{
    private readonly AccountManager _accountManager;

    public CabinetController(AccountManager accountManager)
    {
        _accountManager = accountManager;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Challenge();

        var (result, userInfo) = await _accountManager.GetMyInfoAsync(userId.Value, cancellationToken);
        if (!result.Succeeded || userInfo is null)
            return Challenge();

        return View(userInfo);
    }

    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var userId) ? userId : null;
    }
}
