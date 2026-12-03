using System.ComponentModel.DataAnnotations;

namespace EPYO2.Models
{
    public class Etiqueta
    {
        [Key]
        public int EtiquetaId { get; set; }

        [Required]
        [StringLength(20)]
        public string Cor { get; set; } = "#0d6efd";

        [Required]
        [StringLength(50)]
        public string Titulo { get; set; } = string.Empty;

        // Relacionamento: uma etiqueta pode estar em várias tarefas
        public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
    }
}
