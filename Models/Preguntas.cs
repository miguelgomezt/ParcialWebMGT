using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace ApiConciertos.Models
{
    public class Pregunta
    {
        [Key]
        public Guid PreguntaId { get; set; }

        [Required]
        public string Enunciado { get; set; }
        public string Categoria { get; set; }
        public string Estado { get; set; } = string.Empty;

        public string isActive { get; set; }




    }
}
