using KutuphaneYonetimSistemiMVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KutuphaneYonetimSistemiMVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context; 

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Giriş Sayfası
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == email && x.Password == password);

            if (user != null)
            {
                var claims = new List<Claim>
                {
                    new Claim("UserId", user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
                await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(claimsIdentity));

                // Rolüne göre yönlendir
                return user.Role == "Admin" ? RedirectToAction("Index", "Admin") : RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Email veya şifre hatalı!";
            return View();
        }

        // 2. Kayıt Sayfası
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(User user)
        {
            // Yeni kullanıcıyı "Member" rolüyle kaydet
            user.Role = "Member";
            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // 3. Çıkış İşlemi
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login", "Login");
        }
    }
}