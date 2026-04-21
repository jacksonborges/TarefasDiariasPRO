using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using TarefasDiariasPRO.Data;
using TarefasDiariasPRO.Models;

public class AdminController : Controller
{
    private readonly AppDbContext _ctx;

    public AdminController(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    public IActionResult Index()
    {
        var email = User.Identity?.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);
        if (usuario == null)
            return RedirectToAction("Login", "Auth");

        var filho = _ctx.Filhos.FirstOrDefault(f => f.UsuarioId == usuario.Id);

        if (filho == null)
        {
            return View(new AdminViewModel
            {
                Tarefas = new List<Tarefa>()
            });
        }

        var tarefas = _ctx.Tarefas
            .Where(t => t.FilhoId == filho.Id && !t.Excluido)
            .ToList();

        var pontos = tarefas.Where(t => t.Concluida).Sum(t => t.Pontos);

        var progresso = filho.Meta > 0
            ? (int)((pontos * 100.0) / filho.Meta)
            : 0;

        progresso = Math.Min(progresso, 100);

        var vm = new AdminViewModel
        {
            NomeFilho = filho.Nome,
            Meta = filho.Meta,
            Mesada = filho.Mesada,
            Tarefas = tarefas,
            Pontos = pontos,
            Progresso = progresso
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult Criar(string titulo, int pontos, string icone)
    {
        var email = User.Identity?.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);
        var filho = _ctx.Filhos.FirstOrDefault(f => f.UsuarioId == usuario.Id); // primeiro filho por enquanto

        if (filho == null)
            return RedirectToAction("CriarFilho");

        var tarefa = new Tarefa
        {
            Titulo = titulo,
            Pontos = pontos,
            Icone = icone,
            FilhoId = filho.Id 
        };

        _ctx.Tarefas.Add(tarefa);
        _ctx.SaveChanges();

        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult CriarFilho()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CriarFilho(string nome, int meta, decimal mesada)
    {
        var email = User.Identity?.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);
        if (usuario == null)
            return RedirectToAction("Login", "Auth");

        var filho = new Filho
        {
            Nome = nome,
            Meta = meta,
            Mesada = mesada,
            UsuarioId = usuario.Id
        };

        _ctx.Filhos.Add(filho);
        _ctx.SaveChanges();

        return RedirectToAction("Index", "Tarefas");
    }

    public IActionResult Excluir(int id)
    {
        var email = User.Identity?.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);
        var filho = _ctx.Filhos.FirstOrDefault(f => f.UsuarioId == usuario.Id); // primeiro filho por enquanto

        var tarefa = _ctx.Tarefas.FirstOrDefault(t => t.Id == id && t.FilhoId == filho.Id);

        if (tarefa != null)
        {
            tarefa.Excluido = true;
            _ctx.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    public IActionResult ResetarMes()
    {
        var email = User.Identity?.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);
        var filho = _ctx.Filhos.FirstOrDefault(f => f.UsuarioId == usuario.Id); // primeiro filho por enquanto

        var tarefas = _ctx.Tarefas
            .Where(t => t.FilhoId == filho.Id)
            .ToList();

        foreach (var t in tarefas)
        {
            t.Concluida = false;
            t.DataConclusao = null;
        }

        _ctx.SaveChanges();

        return RedirectToAction("Index");
    }
}

