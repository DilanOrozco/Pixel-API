using Microsoft.AspNetCore.Mvc;
using Pixel_API.Data;
using Pixel_API.Models;

namespace Pixel_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProveedoresController : ControllerBase
    {
        private readonly StoreContext _context;

        public ProveedoresController(StoreContext context)
        {
            _context = context;
        }

        // GET api/proveedores
        [HttpGet]
        public IActionResult Get()
        {
            var proveedores = _context.Proveedores.ToList();
            return Ok(proveedores);
        }

        // GET api/proveedores/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var proveedor = _context.Proveedores.Find(id);
            if (proveedor == null)
            {
                return NotFound();
            }
            return Ok(proveedor);
        }

        // POST api/proveedores
        [HttpPost]
        public IActionResult Create([FromBody] Proveedores proveedor)
        {
            _context.Proveedores.Add(proveedor);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = proveedor.Id }, proveedor);
        }

        // PUT: api/proveedores/5
        [HttpPut("{id}")]

        public IActionResult Update(int id, Proveedores actualizado )
        {
            var proveedor = _context.Proveedores.Find(id);
            if(proveedor == null)
            {
                return NotFound();
            }

            proveedor.email = actualizado.email;
            proveedor.nombre = actualizado.nombre;
            proveedor.telefono = actualizado.telefono;
            proveedor.direccion = actualizado.direccion;
            _context.SaveChanges();
            return Ok(proveedor);

        }

        // DELETE: api/proveedor/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var proveedor = _context.Proveedores.Find(id);
            if(proveedor == null)
            {
                return NotFound();
            }

            _context.Proveedores.Remove(proveedor);
            _context.SaveChanges();
            return NoContent();

        }
    }
}
