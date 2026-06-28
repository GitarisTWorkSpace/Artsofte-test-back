using System.Security.Claims;
using Api.Services;
using Domain.Models;
using Domain.Results;
using Logic;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Areas.Api.Controllers;

[ApiController]
[Area("Api")]
[Route("api/account")]
public sealed class AccountApiController : ControllerBase
{
    private readonly AccountManager _accountManager;
    private readonly IAccountSignInService _signInService;

    public AccountApiController(AccountManager accountManager, IAccountSignInService signInService)
    {
        _accountManager = accountManager;
        _signInService = signInService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var (result, _) = await _accountManager.RegisterAsync(request, cancellationToken);

        return result.Succeeded
            ? Ok()
            : BadRequest(ToErrorResponse(result.Error));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var (result, user) = await _accountManager.LoginAsync(request, cancellationToken);
        if (!result.Succeeded || user is null)
            return BadRequest(ToErrorResponse(result.Error));

        await _signInService.SignInAsync(HttpContext, user);
        return Ok();
    }

    [Authorize]
    [HttpGet("get-my-info")]
    public async Task<IActionResult> GetMyInfo(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var (result, userInfo) = await _accountManager.GetMyInfoAsync(userId.Value, cancellationToken);
        return result.Succeeded
            ? Ok(userInfo)
            : BadRequest(ToErrorResponse(result.Error));
    }

    [Authorize]
    [HttpPost("/api/accpunt/logout")]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }

    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var userId) ? userId : null;
    }

    private static ErrorResponse ToErrorResponse(AccountError? error) =>
        error is null
            ? new ErrorResponse("UnknownError", "Неизвестная ошибка.")
            : new ErrorResponse(error.Code, error.Message);
}
