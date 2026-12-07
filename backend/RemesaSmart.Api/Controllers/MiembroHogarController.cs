using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RemesaSmart.Api.Data;
using RemesaSmart.Api.Models;

namespace RemesaSmart.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MiembroHogarController : ControllerBase
{
    // 
    private readonly ApplicationDbContext _context;

    public MiembroHogarController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MiembroHogar>>> GetMiembros()
    {
        return await _context.MiembrosHogar
        .Include(m => m.Hogar)
        .ToListAsync();
    }

    [HttpPost]
public async Task<ActionResult<MiembroHogar>> CreateMiembro(MiembroHogar miembro)
{
    var hogarExiste = await _context.Hogares
        .AnyAsync(h => h.Id == miembro.HogarId);

    if (!hogarExiste)
    {
        return BadRequest("El hogar indicado no existe.");
    }

    _context.MiembrosHogar.Add(miembro);

    await _context.SaveChangesAsync();

    return Ok(miembro);
}

[HttpPut("{id}")]
public async Task<IActionResult> ActualizarMiembro(int id, MiembroHogar miembro)
{
    var miembroExistente = await _context.MiembrosHogar.FindAsync(id);

    if (miembroExistente == null)
    {
        return NotFound("El miembro no existe.");
    }

    miembroExistente.Nombre = miembro.Nombre;
miembroExistente.Apellido = miembro.Apellido;
miembroExistente.Parentesco = miembro.Parentesco;
miembroExistente.FechaNacimiento = miembro.FechaNacimiento;

await _context.SaveChangesAsync();

return Ok(miembroExistente);
}

[HttpDelete("{id}")]
public async Task<IActionResult> EliminarMiembro(int id)
{
    var miembro = await _context.MiembrosHogar.FindAsync(id);

    if (miembro == null)
    {
        return NotFound("El miembro no existe.");
    }

    _context.MiembrosHogar.Remove(miembro);

    await _context.SaveChangesAsync();

    return Ok("Miembro eliminado correctamente.");
}

    
}