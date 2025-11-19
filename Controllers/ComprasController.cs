using Pixel_API.Data;
using Microsoft.AspNetCore.Mvc;
using Pixel_API.Models;
namespace Pixel_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComprasController : ControllerBase
    {
        private readonly StoreContext _context;
        public ComprasController(StoreContext context)
        {
            _context = context;
        }
        // GET: api/Compras
        [HttpGet]
        public IActionResult GetCompras()
        {
            var compras = _context.Compras.ToList();
            return Ok(compras);
        }
        // GET: api/Compras/5
        [HttpGet("{id}")]
        public IActionResult GetCompra(int id)
        {
            var compra = _context.Compras.Find(id);
            if (compra == null) return NotFound();
            return Ok(compra);
            // POST: api/Compras
        }
        [HttpPost]
        public IActionResult CrearCompras(Compras nuevo)
        {
            _context.Compras.Add(nuevo);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetCompra), new { id = nuevo.Id }, nuevo);
        }
        // PUT: api/Compras/5
        [HttpPut("{id}")]
        public IActionResult ActualizarCompra(int id, Compras actualizado)
        {
            var compra = _context.Compras.Find(id);
            if (compra == null) return NotFound();
            compra.fecha = actualizado.fecha;
            compra.descripcion = actualizado.descripcion;
            compra.total = actualizado.total;
            compra.idProvedores = actualizado.idProvedores;
            _context.SaveChanges();
            return Ok(compra);
        }
        // DELETE: api/productos/5
        [HttpDelete("{id}")]
        public IActionResult EliminarCompra(int id)
        {
            var compra = _context.Compras.Find(id);
            if (compra == null) return NotFound();
            _context.Compras.Remove(compra);
            _context.SaveChanges();
            return NoContent();
        }
    }
}