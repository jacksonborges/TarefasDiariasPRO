using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace TarefasDiariasPRO.Controllers
{
    public class AuthController : Controller
    {
        // 🔓 Tela de login (GET)
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        // 🔐 Login (POST)
        [HttpPost]
        public async Task<IActionResult> Login(string email, string senha)
        {
            if (email == "admin@teste.com" && senha == "123456")
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, email)
                };

                var identity = new ClaimsIdentity(claims, "CookieAuth");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("CookieAuth", principal);

                return RedirectToAction("Index", "Tarefas");
            }

            ViewBag.Erro = "Login inválido";
            return View();
        }

        // 🔓 Logout (opcional, mas recomendo)
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login");
        }
    }
}