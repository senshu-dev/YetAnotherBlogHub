using BlogHub.Domain.Events;
using BlogHub.Identity.Models;
using BlogHub.Identity.Services;
using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogHub.Identity.Controllers;

[Route("[controller]")]
public sealed class AuthorizationController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IIdentityServerInteractionService _interactionService;
    private readonly IUserEventPublisher _userEventPublisher;
    private readonly ILogger<AuthorizationController> _logger;
    private readonly IConfiguration _configuration;

    public AuthorizationController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IIdentityServerInteractionService interactionService,
        IUserEventPublisher userEventPublisher,
        ILogger<AuthorizationController> logger,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _interactionService = interactionService;
        _userEventPublisher = userEventPublisher;
        _logger = logger;
        _configuration = configuration;
    }

    [HttpGet("[action]")]
    public IActionResult Login(string? returnUrl)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost("[action]")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel viewModel,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        var user = await _userManager.FindByNameAsync(viewModel.Username);

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(viewModel);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            viewModel.Password,
            isPersistent: false,
            lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "This account is temporarily locked.");
            return View(viewModel);
        }

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(viewModel);
        }

        return Redirect(GetSafeReturnUrl(viewModel.ReturnUrl));
    }

    [HttpGet("[action]")]
    public IActionResult Register(string? returnUrl)
    {
        return View(new RegisterViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost("[action]")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
        RegisterViewModel viewModel,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = viewModel.Username
        };

        var result = await _userManager.CreateAsync(user, viewModel.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(viewModel);
        }

        await PublishUserCreatedAsync(user, cancellationToken);

        var signInResult = await _signInManager.PasswordSignInAsync(
            user,
            viewModel.Password,
            isPersistent: false,
            lockoutOnFailure: false);

        if (!signInResult.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "The account was created, but sign-in failed.");
            return View(viewModel);
        }

        return Redirect(GetSafeReturnUrl(viewModel.ReturnUrl));
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> Logout(
        string? logoutId,
        CancellationToken cancellationToken)
    {
        await _signInManager.SignOutAsync();

        var context = await _interactionService.GetLogoutContextAsync(
            logoutId ?? string.Empty,
            cancellationToken);

        return Redirect(context.PostLogoutRedirectUri ?? "/");
    }

    [Authorize]
    [HttpGet("[action]")]
    public async Task<IActionResult> Manage()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user is null)
            return Challenge();

        return View(new ManageViewModel(user.UserName ?? "unknown"));
    }

    [Authorize]
    [HttpPost("[action]")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user is null)
            return Challenge();

        var userId = Guid.Parse(user.Id);
        var result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(new ManageViewModel(user.UserName ?? "unknown"));
        }

        await PublishUserDeletedAsync(userId);

        await _signInManager.SignOutAsync();

        var origin = _configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>()?
            .FirstOrDefault();

        return Redirect(origin ?? "/");
    }

    private string GetSafeReturnUrl(string? returnUrl)
    {
        if (Url.IsLocalUrl(returnUrl))
            return returnUrl!;

        return _configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>()?
            .FirstOrDefault() ?? "/";
    }

    private async Task PublishUserCreatedAsync(
        ApplicationUser user,
        CancellationToken cancellationToken)
    {
        try
        {
            await _userEventPublisher.PublishAsync(
                new UserCreatedEvent(Guid.Parse(user.Id), user.UserName ?? "unknown"),
                cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "User {UserId} was created, but the user-created event was not published.",
                user.Id);
        }
    }

    private async Task PublishUserDeletedAsync(Guid userId)
    {
        try
        {
            await _userEventPublisher.PublishAsync(new UserDeletedEvent(userId));
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "User {UserId} was deleted, but the user-deleted event was not published.",
                userId);
        }
    }
}
