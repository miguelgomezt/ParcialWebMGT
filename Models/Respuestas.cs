using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiConciertos.Models
{
    public class Respuestas
    {

        //SE agrega el dataAnnotation de Key para que EF (Entity Framework) conozca cuál es la llave primaria
        [Key]
        //Se agrega DataAnnotation para que el ID se genere automáticamente con la propiedad NewID()
        // para columnas UNIQUEIDENTIFIER
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid RespuestasId { get; set; }
        public string contenido { get; set; }

        [ForeignKey("PreguntaId")]
        public Pregunta? Pregunta { get; set; }
        public DateTime FechaCompra { get; set; } = DateTime.UtcNow;

    }
}
