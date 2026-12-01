using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RemesaSmart.Api.Data;
using RemesaSmart.Api.Models;

//Cada uno tiene una función:
//- Microsoft.AspNetCore.Mvc → nos da ControllerBase, [ApiController], [HttpGet], etc.
//- Microsoft.EntityFrameworkCore → nos permitirá usar EF Core para consultar PostgreSQL.
//- RemesaSmart.Api.Data → necesitamos acceder a ApplicationDbContext.
//- RemesaSmart.Api.Models → necesitamos acceder a Gasto.

namespace RemesaSmart.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GastosControllers : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public GastosControllers(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Gasto>>> GetGastos()
    {
        return await _context.Gastos.ToListAsync();
    }
}