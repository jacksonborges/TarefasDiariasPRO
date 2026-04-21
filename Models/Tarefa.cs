
using System;

namespace TarefasDiariasPRO.Models
{
    public class Tarefa
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public int Pontos { get; set; }
        public bool Concluida { get; set; }
        public string Icone { get; set; }
        public DateTime? DataConclusao { get; set; }
        public bool Excluido { get; set; }

        // 🔗 NOVO RELACIONAMENTO
        public int FilhoId { get; set; }
        public Filho Filho { get; set; }
        public int UsuarioId { get; set; }
    }
}

