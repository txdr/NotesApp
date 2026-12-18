using System.Security.Claims;
using CapNotesApp.Data;
using CapNotesApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace CapNotesApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly NotesData _data;

        public AccountController(NotesData data) => _data = data;

        public IActionResult Login() => View(new LoginModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var account = _data.Accounts.FirstOrDefault(a => a.Username == model.Username);
            if (account == null || account.PasswordHash != Hash(model.Password))
            {
                ModelState.AddModelError("", "That is not the correct password for that account.");
                return View(model);
            }

            await SignIn(account.Username);
            return RedirectToAction("Index", "Notes");
        }

        public IActionResult Register() => View(new RegisterModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (_data.Accounts.Any(a => a.Username == model.UserName))
            {
                ModelState.AddModelError("Username", "Someone else already has that username!");
                return View(model);
            }

            _data.Accounts.Add(new AccountModel
            {
                Id = _data.NextUserId++,
                Username = model.UserName,
                PasswordHash = Hash(model.Password)
            });
            _data.Save();

            await SignIn(model.UserName);
            return RedirectToAction("Index", "Notes");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        private async Task SignIn(string username)
        {
            var identity = new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Name, username) },
                CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));
        }

        private static string Hash(string password)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password)));
        }

    }
}
