using System.ComponentModel.DataAnnotations;

namespace EPYO2.Models
{
    public class Chat
    {
        [Key]
        public int ChatId { get; set; }

        [Required]
        public string Mensagen { get; set; } = string.Empty;

        public bool Status { get; set; } = true;

        public DateTime DataVisualizacao { get; set; } = DateTime.Now;

        public DateTime DataEnvio { get; set; } = DateTime.Now;

        public string Destinatario { get; set; } = string.Empty;

        // Relacionamentos para o chat real da equipe (Etapa 4)
        public int? RemetenteId { get; set; }
        public Pessoa? Remetente { get; set; }

        public int? GrupoId { get; set; }
        public Grupo? Grupo { get; set; }
    }
}