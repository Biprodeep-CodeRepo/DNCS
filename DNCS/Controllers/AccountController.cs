using DNCS.Infrastructure.Identity;
using DNCS.WEB.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DNCS.WEB.Controllers;

public class AccountController(SignInManager<ApplicationUser> signInManager) : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager = signInManager;

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(model);

        // lockoutOnFailure: true -> counts wrong passwords and locks the account (see DI options).
        var result = await _signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

        // FIX: removed _userManager.AddClaimAsync(...). It stored the wrong ID, wrote a new DB row
        // on every login, and only showed up on the *next* login. AppClaimsPrincipalFactory does it now.
        if (result.Succeeded)
        {
            // Only follow local URLs -- prevents "open redirect" to a phishing site.
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Notes");
        }

        if (result.IsLockedOut)
            ModelState.AddModelError(string.Empty, "Account locked due to too many failed attempts. Try again in 5 minutes.");
        else
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");

        return View(model);   // FIX: was View() -- the email field was wiped on failure
    }

    // FIX: logout is now POST-only. As a GET, any page could log you out with <img src="/Account/Logout">.
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
