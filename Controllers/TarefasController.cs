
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

        public IActionResult Index(int? filhoId)
        {
            var tipo = User.FindFirst("Tipo")?.Value;

            Filho filho = null;
            List<Filho> filhos = new();

            if (tipo == "Filho")
            {
                var filhoIdClaim = User.FindFirst("FilhoId")?.Value;

                if (!int.TryParse(filhoIdClaim, out int id))
                    return RedirectToAction("Login", "Auth");

                filho = _ctx.Filhos.FirstOrDefault(f => f.Id == id);

                if (filho == null)
                    return RedirectToAction("Login", "Auth");

                filhos.Add(filho);
            }
            else 
            {
                var email = User.Identity?.Name;

                if (string.IsNullOrEmpty(email))
                    return RedirectToAction("Login", "Auth");

                var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);

                if (usuario == null)
                    return RedirectToAction("Login", "Auth");

                filhos = _ctx.Filhos
                    .Where(f => f.UsuarioId == usuario.Id)
                    .ToList();

                if (!filhos.Any())
                    return View(new DashboardViewModel());

                filho = filhoId.HasValue
                    ? filhos.FirstOrDefault(f => f.Id == filhoId)
                    : null;
            }

            var tarefas = filho != null
                ? _ctx.Tarefas
                    .Where(t => t.FilhoId == filho.Id && !t.Excluido)
                    .ToList()
                : new List<Tarefa>();

            var hoje = DateTime.Today;

            var pontos = tarefas
                .Where(t => t.Concluida)
                .Sum(t => t.Pontos);

            var pontosHoje = tarefas
                .Where(t => t.Concluida &&
                            t.DataConclusao.HasValue &&
                            t.DataConclusao.Value.Date == hoje)
                .Sum(t => t.Pontos);

            var tarefasHoje = tarefas
                .Count(t => t.Concluida &&
                            t.DataConclusao.HasValue &&
                            t.DataConclusao.Value.Date == hoje);

            var progresso = (filho != null && filho.Meta > 0)
                ? (int)((pontos * 100.0) / filho.Meta)
                : 0;

            progresso = Math.Min(progresso, 100);

            int usuarioId;

            // 🔥 se for filho
            if (tipo == "Filho")
            {
                usuarioId = filho.UsuarioId;
            }
            else
            {
                var email = User.Identity?.Name;

                var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);

                if (usuario == null)
                    return RedirectToAction("Login", "Auth");

                usuarioId = usuario.Id;
            }

            var ranking = _ctx.Filhos
                .Where(f => f.UsuarioId == usuarioId)
                .Select(f => new RankingViewModel
                {
                    Nome = f.Nome,
                    Pontos = f.Tarefas
                        .Where(t => t.Concluida && !t.Excluido)
                        .Sum(t => (int?)t.Pontos) ?? 0,
                    Meta = f.Meta
                })
                .ToList()
                .Select(r => new RankingViewModel
                {
                    Nome = r.Nome,
                    Pontos = r.Pontos,
                    Meta = r.Meta,
                    Percentual = r.Meta > 0
                        ? (int)((r.Pontos * 100.0) / r.Meta)
                        : 0
                })
                .OrderByDescending(r => r.Percentual)
                .ToList();

            var vm = new DashboardViewModel
            {
                NomeFilho = filho?.Nome,
                Meta = filho?.Meta ?? 0,
                Mesada = filho?.Mesada ?? 0,
                Pontos = pontos,
                Progresso = progresso,
                Faltam = filho != null ? filho.Meta - pontos : 0,
                PontosHoje = pontosHoje,
                TarefasHoje = tarefasHoje,
                Tarefas = tarefas,
                Filhos = filhos,
                FilhoSelecionadoId = filho?.Id,
                Ranking = ranking
            };

            return View(vm);
        }

        //public IActionResult Index(int? filhoId)
        //{
        //    var email = User.Identity?.Name;

        //    if (string.IsNullOrEmpty(email))
        //        return RedirectToAction("Login", "Auth");

        //    var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);

        //    if (usuario == null)
        //        return RedirectToAction("Login", "Auth");

        //    var filhos = _ctx.Filhos
        //        .Where(f => f.UsuarioId == usuario.Id)
        //        .ToList();

        //    if (!filhos.Any())
        //        return View(new DashboardViewModel());

        //    var filho = filhoId.HasValue
        //        ? filhos.FirstOrDefault(f => f.Id == filhoId)
        //        : null;

        //    var tarefas = filho != null
        //        ? _ctx.Tarefas
        //            .Where(t => t.FilhoId == filho.Id && !t.Excluido)
        //            .ToList()
        //        : new List<Tarefa>();

        //    var hoje = DateTime.Today;

        //    var pontos = tarefas
        //        .Where(t => t.Concluida)
        //        .Sum(t => t.Pontos);

        //    var pontosHoje = tarefas
        //        .Where(t => t.Concluida
        //                 && t.DataConclusao.HasValue
        //                 && t.DataConclusao.Value.Date == hoje)
        //        .Sum(t => t.Pontos);

        //    var tarefasHoje = tarefas
        //        .Count(t => t.Concluida
        //                 && t.DataConclusao.HasValue
        //                 && t.DataConclusao.Value.Date == hoje);

        //    var progresso = (filho != null && filho.Meta > 0)
        //        ? (int)((pontos * 100.0) / filho.Meta)
        //        : 0;

        //    progresso = Math.Min(progresso, 100);

        //    //Ranking calculo pelo percentual
        //    var ranking = _ctx.Filhos
        //     .Where(f => f.UsuarioId == usuario.Id)
        //     .Select(f => new RankingViewModel
        //     {
        //         Nome = f.Nome,

        //         Pontos = f.Tarefas
        //             .Where(t => t.Concluida && !t.Excluido)
        //             .Sum(t => t.Pontos),

        //         Meta = f.Meta
        //     })
        //     .ToList()
        //     .Select(r => new RankingViewModel
        //     {
        //         Nome = r.Nome,
        //         Pontos = r.Pontos,
        //         Meta = r.Meta,
        //         Percentual = r.Meta > 0
        //             ? (int)((r.Pontos * 100.0) / r.Meta)
        //             : 0
        //     })
        //     .OrderByDescending(r => r.Percentual)
        //     .ToList();

        //    var vm = new DashboardViewModel
        //    {
        //        NomeFilho = filho?.Nome,
        //        Meta = filho?.Meta ?? 0,
        //        Mesada = filho?.Mesada ?? 0,
        //        Pontos = pontos,
        //        Progresso = progresso,
        //        Faltam = filho != null ? filho.Meta - pontos : 0,
        //        PontosHoje = pontosHoje,
        //        TarefasHoje = tarefasHoje,
        //        Tarefas = tarefas,             
        //        Filhos = filhos,
        //        FilhoSelecionadoId = filho?.Id,
        //        Ranking = ranking
        //    };

        //    return View(vm);
        //}

        // ✅ CONCLUIR TAREFA (COM FILHO)
        public IActionResult Concluir(int id, int filhoId)
        {
            var email = User.Identity?.Name;

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Auth");

            var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);

            if (usuario == null)
                return RedirectToAction("Login", "Auth");

            var tarefa = _ctx.Tarefas
                .FirstOrDefault(t => t.Id == id && t.Filho.UsuarioId == usuario.Id);

            if (tarefa == null)
                return RedirectToAction("Index");

            tarefa.Concluida = true;
            tarefa.DataConclusao = DateTime.Now;

            _ctx.SaveChanges();

            return RedirectToAction("Index", new { filhoId = filhoId });
        }

    }
}
