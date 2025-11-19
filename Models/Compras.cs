namespace Pixel_API.Models
{
    public class Compras
    {
        public int Id { get; set; } // Clave primaria
        public string fecha { get; set; } = string.Empty;
        public string descripcion { get; set; } = string.Empty;
        public int total { get; set; }
        public int idProvedores { get; set; }
    }
}
