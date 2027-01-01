using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyFirstWithoutInternetMVCApp.Models.Data;
using MyFirstWithoutInternetMVCApp.Models.Entity;
using MyFirstWithoutInternetMVCApp.Models.ViewModels;
using System.Security.Claims;

namespace MyFirstWithoutInternetMVCApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext context;
        private readonly IConfiguration config;

        public AuthController(AppDbContext context ,IConfiguration config)
        {
            this.context = context;
            this.config = config;
        }
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM payload)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(payload);
                }

                if (await context.Users.AnyAsync(u => u.Email == payload.Email))
                {
                    ModelState.AddModelError("Email", "Email already exists");
                    return View(payload);
                }

                var user = new User
                {
                    Name = payload.Name,
                    Email = payload.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(payload.Password),
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.Add(user);
                await context.SaveChangesAsync();

                AddJwtCookie(user);

                return RedirectToAction("Index", "Home");
            } catch (Exception ex) { 
                throw new Exception("An error occurred while registering the user: " + ex.Message);
            }
            
        }

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM payload)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(payload);
                }
                var user = await context.Users.FirstOrDefaultAsync(u => u.Email == payload.Email);
                if (user == null || !BCrypt.Net.BCrypt.Verify(payload.Password, user.PasswordHash))
                {
                    ModelState.AddModelError(string.Empty, "Invalid email or password");
                    return View(payload);
                }

                AddJwtCookie(user);

                return RedirectToAction("Index", "Home");
            }catch(Exception ex)
            {
                throw new Exception("An error occurred while logging in the user: " + ex.Message);
            }
        }

        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwt");
            return RedirectToAction("Login");
        }

        private void AddJwtCookie(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name)
            };

            var Securitykey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

            var creds = new SigningCredentials(Securitykey, SecurityAlgorithms.HmacSha256);

            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(7),
                signingCredentials: creds
            );

            var tokenString = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token);

            Response.Cookies.Append("jwt", tokenString, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddHours(7)
            });
        }
    }
}
