using StellarMinds_Cliente.Enums;

namespace StellarMinds_Cliente.Models.Prestamos
{
    public class PrestamoListadoModel
    {
        public int Id { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EstadoPrestamo EstadoPrestamo { get; set; }
        public int UsuarioId { get; set; }
        public int CoordinadorId { get; set; }
        public bool EstaAtrasado { get; set; }
        public string TelescopioMarca { get; set; }
        public string TelescopioModelo { get; set; }
        public string MonturaMarca { get; set; }
        public string MonturaModelo { get; set; }
        public string CamaraMarca { get; set; }
        public string CamaraModelo { get; set; }
        public string OcularMarca { get; set; }
        public string OcularModelo { get; set; }
    }
}
