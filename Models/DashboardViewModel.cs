using System.Collections.Generic;

namespace TarefasDiariasPRO.Models
{
    public class DashboardViewModel
    {
        public List<Filho> Filhos { get; set; } = new();
        public int? FilhoSelecionadoId { get; set; }
        public string NomeFilho { get; set; }
        public int Meta { get; set; }
        public decimal Mesada { get; set; }
        public int Pontos { get; set; }
        public int Progresso { get; set; }
        public int Faltam { get; set; }
        public int PontosHoje { get; set; }
        public int TarefasHoje { get; set; }
        public List<Tarefa> Tarefas { get; set; } = new();
        public List<RankingViewModel> Ranking { get; set; } = new();
    }
}

