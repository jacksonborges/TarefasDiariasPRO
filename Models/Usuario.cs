using System.Collections.Generic;
using TarefasDiariasPRO.Models;

namespace TarefasDiariasPRO.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public string NomeFilho { get; set; }

        public string Email { get; set; }

        public string Senha { get; set; }

        public bool EmailConfirmado { get; set; }

        public string TokenConfirmacao { get; set; }

        public List<Tarefa> Tarefas { get; set; }
    }
}


