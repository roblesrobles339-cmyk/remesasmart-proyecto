using System.Text.Json.Serialization;
namespace RemesaSmart.Api.Models
{
    public class Categoria
    {
        public int Id {get; set;}
        public string Nombre {get; set;} =string.Empty;
        [JsonIgnore]
        public ICollection<Gasto> Gastos { get; set; } = new List<Gasto>();
    }
}