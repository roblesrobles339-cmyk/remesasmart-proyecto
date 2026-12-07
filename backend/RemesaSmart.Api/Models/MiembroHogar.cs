
namespace RemesaSmart.Api.Models
{
    public class MiembroHogar
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string Parentesco { get; set; } = string.Empty;

        public DateTime FechaNacimiento { get; set; }

        public int HogarId { get; set; }

        public Hogar? Hogar { get; set; }
    }
}
