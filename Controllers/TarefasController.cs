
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
            return View(_ctx.Tarefas.ToList());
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
