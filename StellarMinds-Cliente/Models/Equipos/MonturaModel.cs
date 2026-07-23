using StellarMinds_Cliente.Enum;

namespace StellarMinds_Cliente.Models.Equipos
{
    public class MonturaModel
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int CantDisponible { get; set; }
        public TipoMontura TipoMontura { get; set; }
        public double CargaUtil { get; set; }
        public bool EsComputarizado { get; set; }
    }
}
