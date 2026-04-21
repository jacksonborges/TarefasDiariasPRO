
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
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
            var email = User.Identity?.Name;

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Auth");

            var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);

            if (usuario == null)
                return RedirectToAction("Login", "Auth");

            var filho = _ctx.Filhos
                .FirstOrDefault(f => f.UsuarioId == usuario.Id);

            if (filho == null)
            {
                return View(new DashboardViewModel());
            }

            var tarefas = _ctx.Tarefas
                .Where(t => t.FilhoId == filho.Id && !t.Excluido)
                .ToList();

            var hoje = DateTime.Today;

            var pontos = tarefas
                .Where(t => t.Concluida)
                .Sum(t => t.Pontos);

            var pontosHoje = tarefas
                .Where(t => t.Concluida
                         && t.DataConclusao.HasValue
                         && t.DataConclusao.Value.Date == hoje)
                .Sum(t => t.Pontos);

            var tarefasHoje = tarefas
                .Count(t => t.Concluida
                         && t.DataConclusao.HasValue
                         && t.DataConclusao.Value.Date == hoje);

            var progresso = filho.Meta > 0
                ? (int)((pontos * 100.0) / filho.Meta)
                : 0;

            progresso = Math.Min(progresso, 100);

            var vm = new DashboardViewModel
            {
                NomeFilho = filho.Nome,
                Meta = filho.Meta,
                Mesada = filho.Mesada,
                Pontos = pontos,
                Progresso = progresso,
                Faltam = filho.Meta - pontos,
                PontosHoje = pontosHoje,
                TarefasHoje = tarefasHoje,
                Tarefas = tarefas
            };

            return View(vm);
        }

        public IActionResult Concluir(int id)
        {
            var email = User.Identity?.Name;

            var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);
            var filho = _ctx.Filhos.FirstOrDefault(f => f.UsuarioId == usuario.Id);

            var t = _ctx.Tarefas.FirstOrDefault(x => x.Id == id && x.FilhoId == filho.Id);

            if (t == null)
                return RedirectToAction("Index");

            t.Concluida = true;
            t.DataConclusao = DateTime.Now;

            _ctx.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
