using System.Collections.Generic;

namespace TarefasDiariasPRO.Models
{
    public class AdminViewModel
    {
        public List<Filho> Filhos { get; set; } = new();      
        public int? FilhoSelecionadoId { get; set; }
        public string NomeFilho { get; set; }
        public int Meta { get; set; }
        public decimal Mesada { get; set; }
        public List<Tarefa> Tarefas { get; set; } = new();
        public int Pontos { get; set; }
        public int Progresso { get; set; }
        public List<HistoricoRanking> Historico { get; set; }
    }
}
