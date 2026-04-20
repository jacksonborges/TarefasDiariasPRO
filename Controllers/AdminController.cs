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
        return View(_ctx.Tarefas.ToList());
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
        var t = _ctx.Tarefas.Find(id);
        _ctx.Tarefas.Remove(t);
        _ctx.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult ResetarMes()
    {
        var tarefas = _ctx.Tarefas.ToList();

        foreach (var t in tarefas)
        {
            t.Concluida = false;
        }

        _ctx.SaveChanges();

        return RedirectToAction("Index");
    }
}