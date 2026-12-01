namespace EPYO2.Models
    {
    using Microsoft.EntityFrameworkCore;

    [Keyless]
    public class Etiqueta
    {
        public string Cor { get; set; }
        public string Titulo { get; set; }
    }
}
