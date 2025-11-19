namespace Pixel_API.Models
{
    public class DetalleCompra
    {
        public int Id { get; set; } // Clave primaria
        public string producto { get; set; } = string.Empty;
        public int cantidad { get; set; }
        public int precioUnitario { get; set; }
        public int idCompras { get; set; }

    }
}
