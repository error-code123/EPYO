using System.ComponentModel.DataAnnotations;

namespace EPYO2.Models
{
    public class Tarefa
    {
        [Key]
        public int TarefaId { get; set; }

        [Required]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Descricao { get; set; } = string.Empty;

        public DateTime DataAbertura { get; set; } = DateTime.Now;

        // Nullable: só é preenchida quando a tarefa for concluída
        public DateTime? DataFechamento { get; set; }

        // true = Concluída | false = Em aberto
        public bool Status { get; set; } = false;

        // Colunas do Kanban: "A Fazer", "Em Andamento", "Concluido"
        [Required]
        [StringLength(30)]
        public string Estagio { get; set; } = "A Fazer";

        // Prioridade: "Baixa", "Media", "Alta"
        [Required]
        [StringLength(20)]
        public string Prioridade { get; set; } = "Media";

        // Responsável pela tarefa (Pessoa)
        public int? ResponsavelId { get; set; }
        public Pessoa? Responsavel { get; set; }

        // Equipe/Projeto ao qual a tarefa pertence (Grupo)
        public int? GrupoId { get; set; }
        public Grupo? Grupo { get; set; }

        // Categoria visual (Etiqueta)
        public int? EtiquetaId { get; set; }
        public Etiqueta? Etiqueta { get; set; }
    }
}