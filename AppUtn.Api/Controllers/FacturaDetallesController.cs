using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppUtn.Entidades;

[Route("api/[controller]")]
[ApiController]
public class FacturaDetallesController : ControllerBase
{
    private readonly AppUtnApiContext _context;
    public FacturaDetallesController(AppUtnApiContext context)
    {
        _context = context;
    }

    // GET: api/FacturaDetalle
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FacturaDetalle>>> GetFacturaDetalle()
    {
        return await _context.FacturaDetalles.ToListAsync();
    }

    // GET: api/FacturaDetalle/5
    [HttpGet("{id}")]
    public async Task<ActionResult<FacturaDetalle>> GetFacturaDetalle(int id)
    {
        var facturadetalle = await _context.FacturaDetalles
            .Where(fd => fd.Id == id) // expresion lambda para filtrar por id
            .Include(fd => fd.Factura) // incluir la entidad Factura relacionada
            .Include(fd => fd.Producto) // incluir la entidad Producto relacionada
            .ToListAsync();

        if (facturadetalle == null || facturadetalle.Count == 0)
        {
            return NotFound();
        }

        return facturadetalle[0];
    }

    // PUT: api/FacturaDetalle/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFacturaDetalle(int? id, FacturaDetalle facturadetalle)
    {
        if (id != facturadetalle.Id)
        {
            return BadRequest();
        }

        _context.Entry(facturadetalle).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FacturaDetalleExists(id))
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

    // POST: api/FacturaDetalle
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<FacturaDetalle>> PostFacturaDetalle(FacturaDetalle facturadetalle)
    {
        _context.FacturaDetalles.Add(facturadetalle);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetFacturaDetalle", new { id = facturadetalle.Id }, facturadetalle);
    }

    // DELETE: api/FacturaDetalle/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFacturaDetalle(int? id)
    {
        var facturadetalle = await _context.FacturaDetalles.FindAsync(id);
        if (facturadetalle == null)
        {
            return NotFound();
        }

        _context.FacturaDetalles.Remove(facturadetalle);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FacturaDetalleExists(int? id)
    {
        return _context.FacturaDetalles.Any(e => e.Id == id);
    }
}
