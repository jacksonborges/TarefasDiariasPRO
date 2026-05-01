using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using TarefasDiariasPRO.Data;
using TarefasDiariasPRO.Helpers;
using TarefasDiariasPRO.Models;

public class AdminController : Controller
{
    private readonly AppDbContext _ctx;

    public AdminController(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    public IActionResult Index(int? filhoId)
    {
        if (User.FindFirst("Tipo")?.Value != "Pai")
            return RedirectToAction("Index", "Tarefas");

        var email = User.Identity?.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);
        if (usuario == null)
            return RedirectToAction("Login", "Auth");

        var filhos = _ctx.Filhos
            .Where(f => f.UsuarioId == usuario.Id)
            .ToList();

        var filho = filhoId.HasValue
            ? filhos.FirstOrDefault(f => f.Id == filhoId)
            : null;
              
        var hoje = DateTime.Today;

        foreach (var f in filhos)
        {
            if (f.UltimoReset == null ||
                f.UltimoReset.Value.Month != hoje.Month ||
                f.UltimoReset.Value.Year != hoje.Year)
            {
                var tarefasReset = _ctx.Tarefas
                    .Where(t => t.FilhoId == f.Id && t.Concluida)
                    .ToList();

                foreach (var t in tarefasReset)
                {
                    t.Concluida = false;
                    t.DataConclusao = null;
                }

                f.UltimoReset = hoje;
            }
        }

        _ctx.SaveChanges();

        var tarefas = filho != null
            ? _ctx.Tarefas.Where(t => t.FilhoId == filho.Id && !t.Excluido).ToList()
            : new List<Tarefa>();

        var pontos = tarefas.Where(t => t.Concluida).Sum(t => t.Pontos);

        var progresso = (filho != null && filho.Meta > 0)
            ? (int)((pontos * 100.0) / filho.Meta)
            : 0;

        progresso = Math.Min(progresso, 100);       

        var vm = new AdminViewModel
        {
            Filhos = filhos,
            FilhoSelecionadoId = filho?.Id, 
            NomeFilho = filho?.Nome,
            Meta = filho?.Meta ?? 0,
            Mesada = filho?.Mesada ?? 0,
            Tarefas = tarefas,
            Pontos = pontos,
            Progresso = progresso
        };

        var historico = _ctx.HistoricoRankings
            .Where(h => h.UsuarioId == usuario.Id)
            .OrderByDescending(h => h.DataReferencia)
            .ToList();

        vm.Historico = historico;

        return View(vm);        
    }


    [HttpPost]
    public IActionResult CriarTarefas(string titulo, int pontos, string icone, int filhoId)
    {
        if (User.FindFirst("Tipo")?.Value != "Pai")
            return RedirectToAction("Index", "Tarefas");

        var email = User.Identity?.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);
        if (usuario == null)
            return RedirectToAction("Login", "Auth");

        var filho = _ctx.Filhos
            .FirstOrDefault(f => f.Id == filhoId && f.UsuarioId == usuario.Id);

        if (filhoId <= 0)
        {
            return RedirectToAction("Index");
        }

        var tarefa = new Tarefa
        {
            Titulo = titulo,
            Pontos = pontos,
            Icone = icone,
            FilhoId = filho.Id
        };

        _ctx.Tarefas.Add(tarefa);
        _ctx.SaveChanges();

        return RedirectToAction("Index", new { filhoId = filhoId });
    }

    [HttpGet]
    public IActionResult CriarFilho()
    {
        if (User.FindFirst("Tipo")?.Value != "Pai")
            return RedirectToAction("Index", "Tarefas");

        return View();
    }

    [HttpPost]
    public IActionResult CriarFilho(string nome, int meta, decimal mesada, string usuarioLogin, string senha)
    {
        if (User.FindFirst("Tipo")?.Value != "Pai")
            return RedirectToAction("Index", "Tarefas");

        var email = User.Identity?.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);

        if (usuario == null)
            return RedirectToAction("Login", "Auth");

        if (string.IsNullOrWhiteSpace(nome) || meta <= 0 || mesada <= 0)
        {
            return RedirectToAction("CriarFilho");
        }

        var filho = new Filho
        {
            Nome = nome,
            Meta = meta,
            Mesada = mesada,
            UsuarioId = usuario.Id,
            UsuarioLogin = usuarioLogin,
            Senha = HashHelper.GerarHash(senha)
        };

        _ctx.Filhos.Add(filho);
        _ctx.SaveChanges();

        return RedirectToAction("Index", "Admin");
    }

    public IActionResult ExcluirTarefa(int id, int filhoId)
    {
        if (User.FindFirst("Tipo")?.Value != "Pai")
            return RedirectToAction("Index", "Tarefas");

        var email = User.Identity?.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);
        if (usuario == null)
            return RedirectToAction("Login", "Auth");
      
        var filho = _ctx.Filhos
            .FirstOrDefault(f => f.Id == filhoId && f.UsuarioId == usuario.Id);

        if (filho == null)
            return RedirectToAction("Index");
    
        var tarefa = _ctx.Tarefas
            .FirstOrDefault(t => t.Id == id && t.FilhoId == filho.Id);

        if (tarefa == null)
            return RedirectToAction("Index", new { filhoId });

        if (tarefa.Concluida)
            return RedirectToAction("Index", new { filhoId });

        tarefa.Excluido = true;
        _ctx.SaveChanges();

        return RedirectToAction("Index", new { filhoId });
    }

    public IActionResult ResetarMes(int? filhoId)
    {
        if (User.FindFirst("Tipo")?.Value != "Pai")
            return RedirectToAction("Index", "Tarefas");

        var email = User.Identity?.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);
        if (usuario == null)
            return RedirectToAction("Login", "Auth");

        var filhos = _ctx.Filhos
            .Where(f => f.UsuarioId == usuario.Id)
            .ToList();

        var ranking = filhos
            .Select(f => new
            {
                Filho = f,

                Pontos = _ctx.Tarefas
                    .Where(t => t.FilhoId == f.Id && t.Concluida && !t.Excluido)
                    .Sum(t => (int?)t.Pontos) ?? 0,

                Meta = f.Meta
            })
            .Select(r => new
            {
                r.Filho,
                r.Pontos,
                r.Meta,
                Percentual = r.Meta > 0
                    ? (int)((r.Pontos * 100.0) / r.Meta)
                    : 0
            })
            .OrderByDescending(r => r.Percentual)
            .ToList();

        // 🔥 SALVA HISTÓRICO
        int pos = 1;

        foreach (var r in ranking)
        {
            _ctx.HistoricoRankings.Add(new HistoricoRanking
            {
                UsuarioId = usuario.Id,
                DataReferencia = DateTime.Today,
                NomeFilho = r.Filho.Nome,
                Pontos = r.Pontos,
                Meta = r.Meta,
                Percentual = r.Percentual,
                Posicao = pos
            });

            pos++;
        }

        // 🔥 RESETA
        var tarefas = _ctx.Tarefas
            .Where(t => filhos.Select(f => f.Id).Contains(t.FilhoId) && t.Concluida)
            .ToList();

        foreach (var t in tarefas)
        {
            t.Concluida = false;
            t.DataConclusao = null;
        }

        _ctx.SaveChanges();

        return RedirectToAction("Index", new { filhoId = filhoId });
    }

    [HttpGet]
    public IActionResult EditarFilho(int id)
    {
        if (User.FindFirst("Tipo")?.Value != "Pai")
            return RedirectToAction("Index", "Tarefas");

        var email = User.Identity?.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);
        if (usuario == null)
            return RedirectToAction("Login", "Auth");

        var filho = _ctx.Filhos
            .FirstOrDefault(f => f.Id == id && f.UsuarioId == usuario.Id);

        if (filho == null)
            return RedirectToAction("Index");

        return View(filho);
    }


    [HttpPost]
    public IActionResult EditarFilho(int id, string nome, int meta, string mesada)
    {
        if (User.FindFirst("Tipo")?.Value != "Pai")
            return RedirectToAction("Index", "Tarefas");

        decimal mesadaConvertida;
        bool conversaoOk = decimal.TryParse(mesada,
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture,
            out mesadaConvertida);

        if (!conversaoOk || mesadaConvertida <= 0)
        {           
            TempData["Error"] = "Valor da mesada inválido.";
            return RedirectToAction("EditarFilho", new { id });
        }

        var email = User.Identity?.Name;
        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);
        var filho = _ctx.Filhos.FirstOrDefault(f => f.Id == id && f.UsuarioId == usuario.Id);

        if (filho == null) return RedirectToAction("Index");
               
        filho.Nome = nome;
        filho.Meta = meta;
        filho.Mesada = mesadaConvertida; 

        _ctx.SaveChanges();

        return RedirectToAction("Index", "Admin", new { filhoId = id });
    }
}

