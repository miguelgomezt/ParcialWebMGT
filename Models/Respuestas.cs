using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiConciertos.Models
{
    public class Respuestas
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid RespuestasId { get; set; }
        public string contenido { get; set; }

        [ForeignKey("PreguntaId")]
        public Pregunta? Pregunta { get; set; }
        public DateTime FechaCompra { get; set; } = DateTime.UtcNow;

    }
}
