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


}