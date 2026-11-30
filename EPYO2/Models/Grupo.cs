namespace EPYO2.Models
{
    public class Grupo
    {
        public int IdGrupo { get; set; }
        public string TituloGrupo { get; set; }
        public string Descricao { get; set; }
        public string NivelAcesso { get; set; }
        public bool Status { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}
