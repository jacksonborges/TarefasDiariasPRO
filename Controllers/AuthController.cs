using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TarefasDiariasPRO.Data;
using TarefasDiariasPRO.Helpers;
using TarefasDiariasPRO.Models;

namespace TarefasDiariasPRO.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _ctx;
        
        public AuthController(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string login, string senha)
        {
            var hash = HashHelper.GerarHash(senha);

            var user = _ctx.Usuarios
                .FirstOrDefault(u => u.Email == login && u.Senha == hash);

            if (user != null)
            {
                if (!user.EmailConfirmado)
                {
                    ViewBag.Erro = "Confirme seu email antes de entrar";
                    return View();
                }

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Email),
                    new Claim("Tipo", "Pai"), 
                    new Claim("UsuarioId", user.Id.ToString())
                };

                var identity = new ClaimsIdentity(claims, "CookieAuth");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("CookieAuth", principal);

                return RedirectToAction("Index", "Admin");
            }
                      
            var filho = _ctx.Filhos
                .FirstOrDefault(f => f.UsuarioLogin == login && f.Senha == hash);

            if (filho != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, filho.UsuarioLogin),
                    new Claim("Tipo", "Filho"),
                    new Claim("FilhoId", filho.Id.ToString())
                };

                await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(new ClaimsIdentity(claims, "CookieAuth")));

                return RedirectToAction("Index", "Tarefas");
            }

            ViewBag.Erro = "Usuário ou senha inválidos";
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
        public IActionResult CadastrarUsuario(string email, string senha)
        {
            if (string.IsNullOrEmpty(email) || senha.Length < 6)
            {
                ViewBag.Erro = "Preencha corretamente os campos";
                return View();
            }

            var usuario = new Usuario
            {                
                Email = email,
                Senha = HashHelper.GerarHash(senha),
                EmailConfirmado = true,
                TokenConfirmacao = Guid.NewGuid().ToString()
            };

            _ctx.Usuarios.Add(usuario);
            _ctx.SaveChanges();

            // 👉 link de confirmação
            var link = $"https://localhost:55985/Auth/ConfirmarEmail?token={usuario.TokenConfirmacao}";

            // 🚨 depois vamos enviar email real
            Console.WriteLine("LINK DE CONFIRMAÇÃO:");
            Console.WriteLine(link);

            return RedirectToAction("Login");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ConfirmarEmail(string token)
        {
            var user = _ctx.Usuarios.FirstOrDefault(u => u.TokenConfirmacao == token);

            if (user == null)
                return Content("Token inválido");

            user.EmailConfirmado = true;
            user.TokenConfirmacao = null;

            _ctx.SaveChanges();

            return Content("Email confirmado com sucesso! Já pode logar.");
        }
    }
}

