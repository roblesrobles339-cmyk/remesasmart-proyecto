
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RemesaSmart.Api.Data;
using RemesaSmart.Api.Dtos;
using RemesaSmart.Api.Models;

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

    // Obtener todos los gastos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Gasto>>> GetGastos(int hogarId)
    {
    var hogarExiste = await _context.Hogares
        .AnyAsync(h => h.Id == hogarId);

    if (!hogarExiste)
    {
        return NotFound("El hogar no existe.");
    }

    return await _context.Gastos
        .Where(g => g.HogarId == hogarId)
        .Include(g => g.Categoria)
        .ToListAsync();
}
    // Crear un gasto
    [HttpPost]
    public async Task<ActionResult<Gasto>> CrearGasto(CrearGastoDto dto)
    {
        var categoriaExiste = await _context.Categorias
            .AnyAsync(c => c.Id == dto.CategoriaId);

        if (!categoriaExiste)
        {
            return BadRequest("La categoria no existe.");
        }

        var hogarExiste = await _context.Hogares
            .AnyAsync(h => h.Id == dto.HogarId);

        if (!hogarExiste)
        {
            return BadRequest("El hogar no existe.");
        }

        var gasto = new Gasto
        {
            Descripcion = dto.Descripcion,
            Monto = dto.Monto,
            CategoriaId = dto.CategoriaId,
            Fecha = dto.Fecha,
            HogarId = dto.HogarId
        };

        _context.Gastos.Add(gasto);
        await _context.SaveChangesAsync();

        return Ok(gasto);
    }

    // Actualizar un gasto
    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarGasto(int id, CrearGastoDto dto)
    {
        var gasto = await _context.Gastos.FindAsync(id);

        if (gasto == null)
        {
            return NotFound();
        }

        var categoriaExiste = await _context.Categorias
            .AnyAsync(c => c.Id == dto.CategoriaId);

        if (!categoriaExiste)
        {
            return BadRequest("La categoria no existe.");
        }

        var hogarExiste = await _context.Hogares
            .AnyAsync(h => h.Id == dto.HogarId);

        if (!hogarExiste)
        {
            return BadRequest("El hogar no existe.");
        }

        gasto.Descripcion = dto.Descripcion;
        gasto.Monto = dto.Monto;
        gasto.CategoriaId = dto.CategoriaId;
        gasto.Fecha = dto.Fecha;
        gasto.HogarId = dto.HogarId;

        await _context.SaveChangesAsync();

        return Ok(gasto);
    }

    // Eliminar un gasto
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
