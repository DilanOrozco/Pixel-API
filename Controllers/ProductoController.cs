using Microsoft.AspNetCore.Mvc;
using Pixel_API.Data;
using Pixel_API.Models;

namespace Pixel_API.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class ProductosController : ControllerBase
        {
            private readonly StoreContext _context;

            public ProductosController(StoreContext context)
            {
                _context = context;
            }

            // GET: api/productos
            [HttpGet]
            public IActionResult Get()
            {
                var products = _context.Productos.ToList();
                return Ok(products);
            }

            // GET: api/productos/5
            [HttpGet("{id}")]
            public IActionResult GetProduct(int id)
            {
                var product = _context.Productos.Find(id);
                if (product == null)
                    return NotFound(new { message = "Producto no encontrado" });

                return Ok(product);
            }

            // POST: api/productos
            [HttpPost]
            public IActionResult CreateProduct(Producto producto)
            {
                _context.Productos.Add(producto);
                _context.SaveChanges();

                return CreatedAtAction(nameof(GetProduct), new { id = producto.Id }, producto);
            }

            // PUT: api/productos/5
            [HttpPut("{id}")]
            public IActionResult UpdateProduct(int id, Producto producto)
            {
                var existing = _context.Productos.Find(id);

                if (existing == null)
                    return NotFound(new { message = "Producto no encontrado" });

                // Actualizar propiedades
                existing.Nombre = producto.Nombre;
                existing.Descripcion = producto.Descripcion;
                existing.TipoEstampado = producto.TipoEstampado;
                existing.Tela = producto.Tela;
                existing.Color = producto.Color;
                existing.Talla = producto.Talla;
                existing.Precio = producto.Precio;
                existing.IdProveedor = producto.IdProveedor;

                _context.SaveChanges();

                return Ok(new { message = "Producto actualizado correctamente", producto = existing });
            }

            // DELETE: api/productos/5
            [HttpDelete("{id}")]
            public IActionResult DeleteProduct(int id)
            {
                var product = _context.Productos.Find(id);

                if (product == null)
                    return NotFound(new { message = "Producto no encontrado" });

                _context.Productos.Remove(product);
                _context.SaveChanges();

                return Ok(new { message = "Producto eliminado correctamente" });
            }
        }
    }

