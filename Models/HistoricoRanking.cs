using System;

namespace TarefasDiariasPRO.Models
{
    public class HistoricoRanking
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public DateTime DataReferencia { get; set; } // mês
        public string NomeFilho { get; set; }
        public int Pontos { get; set; }
        public int Meta { get; set; }
        public int Percentual { get; set; }
        public int Posicao { get; set; }
    }
}
