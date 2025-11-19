
using Microsoft.AspNetCore.Mvc;
using Pixel_API.Data;
using Pixel_API.Models;
using System;
namespace Pixel_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DetalleComprasController : ControllerBase
    {
        private readonly StoreContext _context;
        public DetalleComprasController(StoreContext context)
        {
            _context = context;
        }
        // GET: api/DetalleCompras
        [HttpGet]
        public IActionResult GetProductos()
        {
            var productos = _context.DetalleCompras.ToList();
            return Ok(productos);
        }
        // GET: api/DetalleCompras/5
        [HttpGet("{id}")]
        public IActionResult GetProducto(int id)
        {
            var detalleCompra = _context.DetalleCompras.Find(id);
            if (detalleCompra == null) return NotFound();
            return Ok(detalleCompra);
        }
        // POST: api/DetalleCompras
        [HttpPost]
        public IActionResult CrearProducto(DetalleCompra nuevo)
        {
            _context.DetalleCompras.Add(nuevo);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetProducto), new { id = nuevo.Id }, nuevo);
        }
        // PUT: api/DetalleCompras/5
        [HttpPut("{id}")]
        public IActionResult ActualizarProducto(int id, DetalleCompra actualizado)
        {
            var detallecompra = _context.DetalleCompras.Find(id);
            if (detallecompra == null) return NotFound();
            detallecompra.producto = actualizado.producto;
            detallecompra.cantidad = actualizado.cantidad;
            detallecompra.precioUnitario = actualizado.precioUnitario;
            _context.SaveChanges();
            return Ok(detallecompra);
        }
        // DELETE: api/DetallleCompras/5
        [HttpDelete("{id}")]
        public IActionResult EliminarProducto(int id)
        {
            var detallecompra = _context.DetalleCompras.Find(id);
            if (detallecompra == null) return NotFound();
            _context.DetalleCompras.Remove(detallecompra);
            _context.SaveChanges();
            return NoContent();
        }
    }
}