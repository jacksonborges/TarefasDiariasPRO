using System.Collections.Generic;

namespace TarefasDiariasPRO.Models
{
    public class AdminViewModel
    {
        public string NomeFilho { get; set; }
        public int Meta { get; set; }
        public decimal Mesada { get; set; }

        public List<Tarefa> Tarefas { get; set; }

        public int Pontos { get; set; }
        public int Progresso { get; set; }
    }
}
