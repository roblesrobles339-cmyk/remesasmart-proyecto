using System.ComponentModel.DataAnnotations;

namespace RemesaSmart.Api.Dtos;

public class CrearGastoDto
{
    [Required]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal Monto { get; set; }

    [Required]
    public int CategoriaId { get; set; }

    [Range(1, int.MaxValue)]
    public int HogarId { get; set; }

    public DateTime Fecha { get; set; }
}