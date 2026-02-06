using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using segurosApi.Data;
using segurosApi.Models;

namespace segurosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PolizasController : ControllerBase
    {
        private readonly SegurosContext _context;

        public PolizasController(SegurosContext context)
        {
            _context = context;
        }

        // GET: api/Polizas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Poliza>>> GetPoliza()
        {
            return await _context.Polizas
                .Include(p => p.Cliente)
                .Include(p => p.Plan)
                .ToListAsync();
        }

        // GET: api/Polizas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Poliza>> GetPoliza(int id)
        {
            // Añadimos Include para que el JSON traiga los datos del cliente
            var poliza = await _context.Polizas
                .Include(p => p.Cliente)
                .Include(p => p.Plan)
                .FirstOrDefaultAsync(p => p.IdPoliza == id);

            if (poliza == null)
            {
                return NotFound();
            }

            return poliza;
        }

        [HttpGet("filtro")]
        public async Task<ActionResult<IEnumerable<Poliza>>> FiltrarPolizas(
            string? numero,
            string? cliente)
        {
            var query = _context.Polizas
                .Include(p => p.Cliente)
                .Include(p => p.Plan)
                .AsQueryable();

            if (!string.IsNullOrEmpty(numero))
                query = query.Where(p => p.NumeroPoliza.Contains(numero));

            if (!string.IsNullOrEmpty(cliente))
                query = query.Where(p =>
                    p.Cliente.NombreCompleto.Contains(cliente));

            return await query.ToListAsync();
        }

        [HttpGet("resumen-clientes")]
        public async Task<ActionResult> ResumenClientes()
        {
            var resumen = await _context.Polizas
                .Include(p => p.Cliente)
                .Include(p => p.Pagos)
                .GroupBy(p => p.Cliente.NombreCompleto)
                .Select(g => new
                {
                    Cliente = g.Key,
                    CantidadPolizas = g.Count(),
                    TotalPagado = g.SelectMany(p => p.Pagos)
                                    .Sum(p => (double?)p.MontoPago) ?? 0
                })
                .ToListAsync();

            return Ok(resumen);
        }

        // PUT: api/Polizas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPoliza(int id, Poliza poliza)
        {
            if (id != poliza.IdPoliza)
            {
                return BadRequest();
            }

            _context.Entry(poliza).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PolizaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Polizas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Poliza>> PostPoliza(Poliza poliza)
        {
            _context.Polizas.Add(poliza);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPoliza", new { id = poliza.IdPoliza }, poliza);
        }

        // DELETE: api/Polizas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePoliza(int id)
        {
            var poliza = await _context.Polizas.FindAsync(id);
            if (poliza == null)
            {
                return NotFound();
            }

            _context.Polizas.Remove(poliza);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PolizaExists(int id)
        {
            return _context.Polizas.Any(e => e.IdPoliza == id);
        }
    }
}
