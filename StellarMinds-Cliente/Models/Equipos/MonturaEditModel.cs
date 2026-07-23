using StellarMinds_Cliente.Enum;
using System.ComponentModel.DataAnnotations;

namespace StellarMinds_Cliente.Models.Equipos
{
    public class MonturaEditModel
    {
        [Required(ErrorMessage = "Se debe ingresar la marca de la montura")]
        public string Marca { get; set; }

        [Required(ErrorMessage = "Se debe ingresar el modelo de la montura")]
        public string Modelo { get; set; }

        [Required(ErrorMessage = "Se debe ingresar un valor")]
        [Range(0, int.MaxValue)]
        public int CantDisponible { get; set; }

        [Required(ErrorMessage = "Se debe ingresar el tipo de montura")]
        public TipoMontura TipoMontura { get; set; }

        [Required(ErrorMessage = "Se debe ingresar la carga útil de la montura")]
        [Range(0.1, double.MaxValue, ErrorMessage = "La carga útil debe ser mayor a cero")]
        public double CargaUtil { get; set; }

        public bool EsComputarizado { get; set; }
    }
}
