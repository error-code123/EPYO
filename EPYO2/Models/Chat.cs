namespace EPYO2.Models
{
    public class Chat
    {
        public int ChatId { get; set; }
        public string Mensagen { get; set; }
        public bool Status { get; set; }
        public DateTime DataVisualizacao { get; set; }
        public string Destinatario { get; set; }
    }
}
