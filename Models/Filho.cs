using System;
using System.Collections.Generic;

namespace TarefasDiariasPRO.Models
{
    public class Filho
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Meta { get; set; }
        public decimal Mesada { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        public List<Tarefa> Tarefas { get; set; }
        public DateTime? UltimoReset { get; set; }
        public string UsuarioLogin { get; set; }
        public string Senha { get; set; }

    }
}
