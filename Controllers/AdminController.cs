using Microsoft.AspNetCore.Mvc;
using TarefasDiariasPRO.Data;
using TarefasDiariasPRO.Models;
using System.Linq;

public class AdminController : Controller
{
    private readonly AppDbContext _ctx;

    public AdminController(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    public IActionResult Index()
    {
        var email = User.Identity.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);

        if (usuario == null)
            return RedirectToAction("Login", "Auth");

        var tarefas = _ctx.Tarefas
            .Where(t => t.UsuarioId == usuario.Id && !t.Excluido)
            .ToList();

        return View(tarefas);
    }

    [HttpPost]
    public IActionResult Criar(string titulo, int pontos, string icone)
    {
        var email = User.Identity.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);

        var tarefa = new Tarefa
        {
            Titulo = titulo,
            Pontos = pontos,
            Icone = icone,
            UsuarioId = usuario.Id
        };

        _ctx.Tarefas.Add(tarefa);
        _ctx.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult Excluir(int id)
    {
        var tarefa = _ctx.Tarefas.Find(id);

        if (tarefa != null)
        {
            tarefa.Excluido = true;
            _ctx.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    public IActionResult ResetarMes()
    {
        var email = User.Identity.Name;

        var usuario = _ctx.Usuarios.FirstOrDefault(u => u.Email == email);

        var tarefas = _ctx.Tarefas
            .Where(t => t.UsuarioId == usuario.Id && !t.Excluido)
            .ToList();

        foreach (var t in tarefas)
        {
            t.Concluida = false;
            t.DataConclusao = null; // 🔥 importante também resetar data
        }

        _ctx.SaveChanges();

        return RedirectToAction("Index");
    }
}