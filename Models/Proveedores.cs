using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Pixel_API.Models
{
    public class Proveedores
    {
        public int Id { get; set; }
        public string nombre { get; set; } = string.Empty;
        public int telefono { get; set; }
        public string direccion { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
    }
}
