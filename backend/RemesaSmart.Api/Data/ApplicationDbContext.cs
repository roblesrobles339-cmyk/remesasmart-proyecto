using Microsoft.EntityFrameworkCore;
using RemesaSmart.Api.Models;

namespace RemesaSmart.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Hogar> Hogares { get; set; }
    public DbSet<MiembroHogar> MiembrosHogar { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Gasto> Gastos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>()
        .HasOne(u => u.Hogar)
        .WithOne(h => h.Usuario)
        .HasForeignKey<Usuario>(u => u.HogarId);

        modelBuilder.Entity<MiembroHogar>()
        .HasOne(m => m.Hogar)
        .WithMany(h => h.Miembros)
        .HasForeignKey(m => m.HogarId);

        modelBuilder.Entity<Gasto>()
        .HasOne(g => g.Hogar)
        .WithMany()
        .HasForeignKey(g => g.HogarId);

    modelBuilder.Entity<Categoria>().HasData(
        new Categoria {Id = 1, Nombre = "Alimentacion"},
        new Categoria {Id = 2, Nombre = "Transporte"},
        new Categoria {Id = 3, Nombre = "Vivienda" },
        new Categoria {Id = 4, Nombre = "Salud"},
        new Categoria {Id = 5, Nombre = "Educacion"}
         );
        }
    }
}