using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Campus_Lost_Found.Data;
using MVC_Campus_Lost_Found.Models;

namespace MVC_Campus_Lost_Found.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Account/Login
        // This shows the empty login form
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: Account/Login
        // This runs when the admin clicks the Log in button. It is my version of btnLogin_Click.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // If a box is empty, I show the form again with the messages
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // I hash the password the person typed. I never save or compare the real password.
            string passwordHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(model.Password))).ToLowerInvariant();

            // I look for a user with this username AND this hash. This is only a SELECT.
            var user = await _context.Users.FirstOrDefaultAsync(
                u => u.Username == model.Username.Trim() && u.PasswordHash == passwordHash);

            if (user == null)
            {
                // I do not say which part was wrong, so nobody can guess usernames
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(model);
            }

            // The details match, so I create the login cookie
            var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.Username) };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            // If the admin wanted a specific page, I send them there. Otherwise to Manage Items.
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }
            return RedirectToAction("Manage", "Items");
        }

        // POST: Account/Logout
        // I use POST so that a link on another website cannot log the admin out
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}