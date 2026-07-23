using System.ComponentModel.DataAnnotations;

namespace StellarMinds_Cliente.Models.Observaciones
{
    public class ObservacionAltaModel
    {
        [Required(ErrorMessage = "Se debe ingresar un préstamo")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID del préstamo debe ser mayor a cero")]
        public int PrestamoId { get; set; }

        [Required(ErrorMessage = "Se debe ingresar un objeto celeste")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID del objeto celeste debe ser mayor a cero")]
        public int ObjetoCelesteId { get; set; }
        [Required(ErrorMessage = "Se debe ingresar la fecha de la observación")]
        public DateOnly Fecha { get; set; }
        public ResultadoEvaluacionModel ResultadoEvaluacion { get; set; }

    }
}
