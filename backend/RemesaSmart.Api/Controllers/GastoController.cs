using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RemesaSmart.Api.Data;
using RemesaSmart.Api.Dtos;
using RemesaSmart.Api.Models;
//Cada uno tiene una función:
//- Microsoft.AspNetCore.Mvc → nos da ControllerBase, [ApiController], [HttpGet], etc.
//- Microsoft.EntityFrameworkCore → nos permitirá usar EF Core para consultar PostgreSQL.
//- RemesaSmart.Api.Data → necesitamos acceder a ApplicationDbContext.
//- RemesaSmart.Api.Models → necesitamos acceder a Gasto.

namespace RemesaSmart.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GastosController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public GastosController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Gasto>>> GetGastos()
    {
        return await _context.Gastos
            .Include(g => g.Categoria) // Incluye la categoría relacionada
            .ToListAsync();
        
    }

    [HttpPost]
public async Task<ActionResult<Gasto>> CrearGasto(CrearGastoDto dto)
    {
        var categoriaExiste = await _context.Categorias
            .AnyAsync(c => c.Id == dto.CategoriaId);

            if (!categoriaExiste)
        {
            return BadRequest("La categoria no existe.");
        }
    var gasto = new Gasto
    {
        Descripcion = dto.Descripcion,
        Monto = dto.Monto,
        CategoriaId = dto.CategoriaId,
        Fecha = dto.Fecha
    };

    _context.Gastos.Add(gasto);
    await _context.SaveChangesAsync();

    return Ok(gasto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarGasto(int id, CrearGastoDto dto)
    {
        var gasto = await _context.Gastos.FindAsync(id);

        if(gasto == null)
        {
            return NotFound();
        }

        var categoriaExiste = await _context.Categorias
            .AnyAsync(c => c.Id == dto.CategoriaId);

        if (!categoriaExiste)
        {
            return BadRequest("La categoria no existe.");
        }

        gasto.Descripcion =dto.Descripcion;
        gasto.Monto = dto.Monto;
        gasto.CategoriaId = dto.CategoriaId;
        gasto.Fecha = dto.Fecha;

        await _context.SaveChangesAsync();
        return Ok(gasto);
    }

    [HttpDelete("{id}")]
public async Task<IActionResult> EliminarGasto(int id)
{
    var gasto = await _context.Gastos.FindAsync(id);

    if (gasto == null)
    {
        return NotFound();
    }

    _context.Gastos.Remove(gasto);

    await _context.SaveChangesAsync();

    return NoContent();
}

}
