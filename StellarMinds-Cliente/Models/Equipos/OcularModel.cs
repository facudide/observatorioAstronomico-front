namespace StellarMinds_Cliente.Models.Equipos
{
    public class OcularModel
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int CantDisponible { get; set; }

        public double Diametro { get; set; }
        public double AnguloVision { get; set; }
    }
}
