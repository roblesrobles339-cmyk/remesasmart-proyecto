
using System.Text.Json.Serialization;

namespace RemesaSmart.Api.Models;

public class Gasto
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = string.Empty;

    public decimal Monto { get; set; }

    public int CategoriaId { get; set; }

    public Categoria? Categoria { get; set; }

    public DateTime Fecha { get; set; }

    // Relación con el hogar al que pertenece el gasto
    public int HogarId { get; set; }

    [JsonIgnore]
    public Hogar? Hogar { get; set; }
}
