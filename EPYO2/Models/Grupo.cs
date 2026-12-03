using System.ComponentModel.DataAnnotations;

namespace EPYO2.Models
{
    public class Grupo
    {
        [Key]
        public int GrupoId { get; set; }

        [Required]
        [StringLength(100)]
        public string TituloGrupo { get; set; } = string.Empty;

        [StringLength(500)]
        public string Descricao { get; set; } = string.Empty;

        [StringLength(50)]
        public string NivelAcesso { get; set; } = "Privado";

        public bool Status { get; set; } = true;

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        // Criador do grupo (Equipe)
        public int? CriadorId { get; set; }
        public Pessoa? Criador { get; set; }

        // Relacionamentos
        public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
        public ICollection<Chat> Mensagens { get; set; } = new List<Chat>();
    }
}


