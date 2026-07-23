using StellarMinds_Cliente.Enums;

namespace StellarMinds_Cliente.Models.Equipos
{
    public class CamaraModel
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }

        public int CantDisponible { get; set; }
        public TipoSensor TipoSensor { get; set; }
        public string Resolucion { get; set; }
        public double PixelSize { get; set; }
    }
}
