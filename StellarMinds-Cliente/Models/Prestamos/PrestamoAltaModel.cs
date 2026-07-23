using StellarMinds_Cliente.Enums;
using System.ComponentModel.DataAnnotations;

namespace StellarMinds_Cliente.Models.Prestamos
{
    public class PrestamoAltaModel
    {
        [Required(ErrorMessage = "Se debe ingresar la fecha de inicio del préstamo")]
        public DateOnly FechaInicio { get; set; }
        [Required(ErrorMessage = "Se debe ingresar la fecha de fin del préstamo")]
        public DateOnly FechaFin { get; set; }

        public EstadoPrestamo EstadoPrestamo { get; set; }

        public int CoordinadorId { get; set; }
        public int SocioId { get; set; }

        [Required(ErrorMessage = "Se debe ingresar un telescopio")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID del telescopio debe ser mayor a cero")]
        public int TelescopioId { get; set; }

        [Required(ErrorMessage = "Se debe ingresar una montura")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID de la montura debe ser mayor a cero")]
        public int MonturaId { get; set; }

        public int? CamaraId { get; set; }

        public int? OcularId { get; set; }
    }
}
