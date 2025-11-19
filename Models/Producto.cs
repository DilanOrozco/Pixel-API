namespace Pixel_API.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string TipoEstampado { get; set; } = string.Empty;
        public string Tela { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Talla { get; set; } = string.Empty;
        public string Precio { get; set; } = string.Empty;
        public string IdProveedor { get; set; } = string.Empty;
    }
}
