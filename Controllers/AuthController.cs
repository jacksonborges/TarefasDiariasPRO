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
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }
   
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
      
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login");
        }
      
        [HttpGet]
        [AllowAnonymous]
        public IActionResult CadastrarUsuario()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public IActionResult CadastrarUsuario(string nomeFilho, string email, string senha)
        {
            if (string.IsNullOrEmpty(nomeFilho) || string.IsNullOrEmpty(email) || senha.Length < 6)
            {
                ViewBag.Erro = "Preencha corretamente os campos";
                return View();
            }

            // 👉 Aqui depois vamos salvar no banco

            return RedirectToAction("Login");
        }
    }
}