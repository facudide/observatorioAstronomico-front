using StellarMinds_Cliente.Enum;

namespace StellarMinds_Cliente.Models.Equipos
{
    public class TelescopioModel
    {
        public int Id { get; set; }

        public string Marca { get; set; }

        public string Modelo { get; set; }

        public int CantDisponible { get; set; }

        public double Apertura { get; set; }
        public RelacionFocal RelacionFocal { get; set; }
        public double DistanciaFocal { get; set; }
        public double Peso { get; set; }
    }
}
