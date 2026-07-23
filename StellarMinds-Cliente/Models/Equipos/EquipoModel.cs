namespace StellarMinds_Cliente.Models.Equipos
{
    public class EquipoModel
    {
        public int Id { get; set; }
        public string Marca { get; set; }

        public string Modelo { get; set; }

        public int CantDisponible { get; set; }

        public string TipoEquipo { get; set; }
    }
}
