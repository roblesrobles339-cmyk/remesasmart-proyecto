using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RemesaSmart.Api.Data;
using RemesaSmart.Api.Models;

namespace RemesaSmart.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HogarController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public HogarController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Hogar>>> GetHogares()
    {
        return await _context.Hogares.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Hogar>> CrearHogar(Hogar hogar)
    {
        _context.Hogares.Add(hogar);
        await _context.SaveChangesAsync();

        return Ok(hogar);
    }

    [HttpPut("{id}")]
public async Task<IActionResult> ActualizarHogar(int id, Hogar hogar)
{
    var hogarExistente = await _context.Hogares.FindAsync(id);

    if (hogarExistente == null)
    {
        return NotFound();
    }

    hogarExistente.Nombre = hogar.Nombre;
    hogarExistente.Ciudad = hogar.Ciudad;
    hogarExistente.CodigoPostal = hogar.CodigoPostal;
    hogarExistente.NumeroVivienda = hogar.NumeroVivienda;
    hogarExistente.Calle = hogar.Calle;

    await _context.SaveChangesAsync();

    return Ok(hogarExistente);
}

        [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarHogar(int id)
    {
        var hogar = await _context.Hogares.FindAsync(id);

        if (hogar == null)
        {
            return NotFound();
        }

        _context.Hogares.Remove(hogar);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}