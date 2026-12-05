
//permite utulizar los controladores y la rutas HTTP
using Microsoft.AspNetCore.Mvc;
//permite consultar la base de datos con EF Core
using Microsoft.EntityFrameworkCore;
//Accede a nuestro ApplicationDbContext
using RemesaSmart.Api.Data;
//accede al modelo de Usuario
using RemesaSmart.Api.Models;

namespace RemesaSmart.Api.Controllers;

//Configura el comportamiento de la Api
[ApiController]
//define la ruta /api/usuario para acceder a este controlador
[Route("api/[controller]")]
//proporciona funcionalidades para responder salicitudes HTTP
public class UsuarioController : ControllerBase
{
    private readonly ApplicationDbContext _context;

public UsuarioController(ApplicationDbContext context)
{
    _context = context;
}

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
    {
        return await _context.Usuarios

            //
            .Include(u => u.Hogar)
            .ToListAsync();
    }

    [HttpPost]
public async Task<ActionResult<Usuario>> CrearUsuario(Usuario usuario)
{
    var hogarExiste = await _context.Hogares
        .AnyAsync(h => h.Id == usuario.HogarId);

    if (!hogarExiste)
    {
        return BadRequest("El hogar indicado no existe.");
    }

    _context.Usuarios.Add(usuario);

    await _context.SaveChangesAsync();

    return Ok(usuario);
}

[HttpPut("{id}")]
public async Task<IActionResult> ActualizarUsuario(int id, Usuario usuario)
{
    var usuarioExistente = await _context.Usuarios.FindAsync(id);

    if (usuarioExistente == null)
    {
        return NotFound();
    }

    usuarioExistente.Nombre = usuario.Nombre;
    usuarioExistente.Apellido = usuario.Apellido;
    usuarioExistente.Correo = usuario.Correo;
    usuarioExistente.FechaNacimiento = usuario.FechaNacimiento;

    await _context.SaveChangesAsync();

    return Ok(usuarioExistente);
}

[HttpDelete("{id}")]
public async Task<IActionResult> EliminarUsuario(int id)
{
    var usuario = await _context.Usuarios.FindAsync(id);

    if (usuario == null)
    {
        return NotFound();
    }

    _context.Usuarios.Remove(usuario);

    await _context.SaveChangesAsync();

    return NoContent();
}

}