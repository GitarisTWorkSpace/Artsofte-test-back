using Api.Services;
using Domain.Models;
using Domain.Results;
using Logic;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("account")]
public sealed class AccountController : Controller
{
    private readonly AccountManager _accountManager;
    private readonly IAccountSignInService _signInService;

    public AccountController(AccountManager accountManager, IAccountSignInService signInService)
    {
        _accountManager = accountManager;
        _signInService = signInService;
    }

    [HttpGet("register")]
    public IActionResult Register() => View(new RegisterRequest());

    [HttpPost("register")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(request);

        var (result, user) = await _accountManager.RegisterAsync(request, cancellationToken);
        if (!result.Succeeded)
        {
            AddModelError(result.Error);
            return View(request);
        }

        return View("RegisterSuccess", user);
    }

    [HttpGet("login")]
    public IActionResult Login() => View(new LoginRequest());

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(request);

        var (result, user) = await _accountManager.LoginAsync(request, cancellationToken);
        if (!result.Succeeded || user is null)
        {
            ModelState.AddModelError(nameof(LoginRequest.Phone), "Ошибка авторизации");
            return View(request);
        }

        await _signInService.SignInAsync(HttpContext, user);
        return RedirectToAction("Index", "Cabinet");
    }

    [Authorize]
    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private void AddModelError(AccountError? error)
    {
        if (error is null)
            return;

        ModelState.AddModelError(error.FieldName ?? string.Empty, error.Message);
    }
}
