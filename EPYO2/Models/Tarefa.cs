namespace EPYO2.Models
{
    public class Tarefa
    {
        public int TarefaId { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime DataFechamento { get; set; }
        //public int UsuarioId { get; set; }
        public bool Status { get; set; }
    }
}
