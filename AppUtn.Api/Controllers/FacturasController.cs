using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppUtn.Entidades;

[Route("api/[controller]")]
[ApiController]
public class FacturasController : ControllerBase
{
    private readonly AppUtnApiContext _context;
    public FacturasController(AppUtnApiContext context)
    {
        _context = context;
    }

    // GET: api/Factura
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Factura>>> GetFactura()
    {
        return await _context.Facturas.ToListAsync();
    }

    // GET: api/Factura/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Factura>> GetFactura(int id)
    {
        var factura = await _context
            .Facturas
            .Where(f => f.Id == id) // expresion lambda para filtrar por id
            .Include(f => f.Cliente) // incluir la entidad Cliente relacionada
            .Include(f => f.Proveedor) // incluir la entidad Proveedor relacionada
            .Include(f => f.FacturaDetalles)// incluir la entidad FacturaDetalle relacionada
            .ThenInclude(fd => fd.Producto) // incluir la entidad Producto relacionada a FacturaDetalle
            .ToListAsync();
            

        if (factura == null || factura.Count == 0)
        {
            return NotFound();
        }

        return factura[0];
    }

    // PUT: api/Factura/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFactura(int? id, Factura factura)
    {
        if (id != factura.Id)
        {
            return BadRequest();
        }

        _context.Entry(factura).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FacturaExists(id))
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

    // POST: api/Factura
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Factura>> PostFactura(Factura factura)
    {
        _context.Facturas.Add(factura);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetFactura", new { id = factura.Id }, factura);
    }

    // DELETE: api/Factura/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFactura(int? id)
    {
        var factura = await _context.Facturas.FindAsync(id);
        if (factura == null)
        {
            return NotFound();
        }

        _context.Facturas.Remove(factura);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FacturaExists(int? id)
    {
        return _context.Facturas.Any(e => e.Id == id);
    }
}
