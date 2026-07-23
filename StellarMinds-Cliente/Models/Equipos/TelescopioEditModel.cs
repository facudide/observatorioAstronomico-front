using StellarMinds_Cliente.Enum;
using System.ComponentModel.DataAnnotations;

namespace StellarMinds_Cliente.Models.Equipos
{
    public class TelescopioEditModel
    {
        [Required(ErrorMessage = "Se debe ingresar la marca del telescopio")]
        public string Marca { get; set; }
        [Required(ErrorMessage = "Se debe ingresar el modelo del telescopio")]
        public string Modelo { get; set; }
        [Required(ErrorMessage = "Se debe ingresar un valor")]
        [Range(0, int.MaxValue)]
        public int CantDisponible { get; set; }

        [Required(ErrorMessage = "Se debe ingresar la apertura del telescopio")]
        [Range(0.1, double.MaxValue, ErrorMessage = "El número debe ser mayor a cero")]
        public double Apertura { get; set; }

        [Required(ErrorMessage = "Se debe ingresar la relación focal del telescopio")]
        public RelacionFocal RelacionFocal { get; set; }


        [Required(ErrorMessage = "Se debe ingresar la distancia focal del telescopio")]
        [Range(0.1, double.MaxValue, ErrorMessage = "El número debe ser mayor a cero")]
        public double DistanciaFocal { get; set; }



        [Required(ErrorMessage = "Se debe ingresar el peso del telescopio")]
        [Range(0.1, double.MaxValue, ErrorMessage = "El número debe ser mayor a cero")]
        public double Peso { get; set; }
    }
}
