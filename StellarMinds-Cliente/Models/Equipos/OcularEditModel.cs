using System.ComponentModel.DataAnnotations;

namespace StellarMinds_Cliente.Models.Equipos
{
    public class OcularEditModel
    {
        [Required(ErrorMessage = "Se debe ingresar la marca del ocular")]
        public string Marca { get; set; }
        [Required(ErrorMessage = "Se debe ingresar el modelo del ocular")]
        public string Modelo { get; set; }
        [Required(ErrorMessage = "Se debe ingresar un valor")]
        [Range(0, int.MaxValue)]
        public int CantDisponible { get; set; }
        [Required(ErrorMessage = "Se debe ingresar el diámetro del ocular")]
        [Range(0.1, double.MaxValue, ErrorMessage = "El número debe ser mayor a cero")]
        public double Diametro { get; set; }
        [Required(ErrorMessage = "Se debe ingresar el ángulo de visión del ocular")]
        [Range(0.1, double.MaxValue, ErrorMessage = "El número debe ser mayor a cero")]
        public double AnguloVision { get; set; }
    }
}
