using CarSales.Models.Forms;
using CarSales.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;
using Microsoft.AspNetCore.Authorization;

namespace CarSales.Controllers
{

    [EnableRateLimiting("fixed")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly UserManager<IdentityUserModel> _userManager;
        private readonly SignInManager<IdentityUserModel> _signInManager;
        private readonly ILogger<UserController> _logger;

        private string ClientIp => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "-";
        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        public UserController(
            UserManager<IdentityUserModel> userManager,
            SignInManager<IdentityUserModel> signInManager,
            ILogger<UserController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }


        [HttpGet]
        [Route("/accessdenied")]
        public IActionResult AccessDenied()
        {
            _logger.LogWarning("Access denied user={UserId} ip={Ip}", CurrentUserId ?? "-", ClientIp);
            return View();
        }

        [HttpGet]
        [Route("/register")]
        public async Task<IActionResult> Register()
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null && await _userManager.FindByIdAsync(userId) != null)
            {
                return RedirectToAction("Index", "Car");
            }
            return View();
        }


        [HttpGet]
        [Route("/")]
        [Route("/login")]
        public async Task<IActionResult> Login()
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null && await _userManager.FindByIdAsync(userId) != null)
            {
                return RedirectToAction("Index", "Car");
            }
            return View();
        }
        

        [HttpPost]
        [Route("/register")]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Register([FromForm] RegisterFormModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid registration data.";
                return Unauthorized();
            }

            IdentityUserModel user = new IdentityUserModel
            {
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };

            IdentityResult result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                SignInResult loginResult = await _signInManager.PasswordSignInAsync(user, model.Password, false, lockoutOnFailure: false);
                if (!loginResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);
                    TempData["Error"] = "Unable to register.";
                    return Unauthorized();
                }

                _logger.LogInformation("Registration succeeded user={UserId} ip={Ip}", user.Id, ClientIp);
                TempData["Success"] = "Registration successful!";
                return Ok();
            }

            TempData["Error"] = string.Join(", ", result.Errors.Select(e => e.Description));
            return Unauthorized();
        }


        [HttpPost]
        [Route("/login")]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login([FromForm] LoginFormModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid login data.";
                return BadRequest();
            }

            IdentityUserModel? user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null) {
                _logger.LogWarning("Failed login reason=unknown-user user=- ip={Ip}", ClientIp);
                TempData["Error"] = "Login failed.";
                return BadRequest();
            }

            SignInResult result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
            {
                _logger.LogInformation("Login succeeded user={UserId} ip={Ip}", user.Id, ClientIp);
                TempData["Success"] = "Login successful!";
                return Ok();
            }

            _logger.LogWarning("Failed login reason={Reason} user={UserId} ip={Ip}",
                result.IsLockedOut ? "locked-out" : "wrong-password", user.Id, ClientIp);
            TempData["Error"] = "Login failed.";
            return BadRequest();
        }


        [HttpPost]
        [Route("/logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            _logger.LogInformation("Logout user={UserId}", CurrentUserId);
            await _signInManager.SignOutAsync();
            return Ok();
        }
    }
}
