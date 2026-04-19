
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

            var tarefas = _ctx.Tarefas.ToList();

            ViewBag.NomeFilho = usuario?.NomeFilho ?? "Criança";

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
            _ctx.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
