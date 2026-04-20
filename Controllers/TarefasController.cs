
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using TarefasDiariasPRO.Data;
using TarefasDiariasPRO.Models;

namespace TarefasDiariasPRO.Controllers
{
    [Authorize]
    public class TarefasController : Controller
    {
        private readonly AppDbContext _ctx;

        public TarefasController(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        public IActionResult Index()
        {
            var email = User.Identity.Name;

            var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);

            if (usuario == null)
                return RedirectToAction("Login", "Auth");

            var hoje = DateTime.Today;

            var tarefas = _ctx.Tarefas
                .Where(t => t.UsuarioId == usuario.Id && !t.Excluido)
                .ToList();

            ViewBag.NomeFilho = usuario.NomeFilho;

            return View(tarefas);
        }

        [HttpPost]
        public IActionResult Criar(string titulo, int pontos)
        {
            _ctx.Tarefas.Add(new Tarefa { Titulo = titulo, Pontos = pontos });
            _ctx.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Concluir(int id)
        {
            var t = _ctx.Tarefas.Find(id);
            t.Concluida = true;
            t.DataConclusao = DateTime.Now;
            _ctx.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
