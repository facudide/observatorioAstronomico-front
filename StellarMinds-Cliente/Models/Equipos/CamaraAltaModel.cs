using StellarMinds_Cliente.Enums;
using System.ComponentModel.DataAnnotations;

namespace StellarMinds_Cliente.Models.Equipos
{
    public class CamaraAltaModel
    {
        [Required(ErrorMessage = "Se debe ingresar la marca de la cámara")]
        public string Marca { get; set; }
        [Required(ErrorMessage = "Se debe ingresar el modelo de la cámara")]
        public string Modelo { get; set; }

        [Required(ErrorMessage = "Se debe ingresar un valor")]
        [Range(0, int.MaxValue)]
        public int CantDisponible { get; set; }

        [Required(ErrorMessage = "Se debe ingresar el tipo de sensor")]
        public TipoSensor TipoSensor { get; set; }

        [Required(ErrorMessage = "Se debe ingresar la resolución de la cámara")]
        [RegularExpression(@"^\d+x\d+$", ErrorMessage = "La resolución debe tener el formato NxN (ej: 1920x1080)")]
        public string Resolucion { get; set; }
        [Required(ErrorMessage = "Se debe ingresar el tamaño de píxel de la cámara")]
        [Range(1, double.MaxValue, ErrorMessage = "El número debe ser mayor o igual a 1")]
        public double PixelSize { get; set; }
    }
}
