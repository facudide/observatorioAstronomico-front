using StellarMinds_Cliente.Enums;

namespace StellarMinds_Cliente.Models.Prestamos
{
    public class PrestamoDevolucionModel
    {
        public int PrestamoId { get; set; }
        public int SocioId { get; set; }
        public EstadoPrestamo EstadoPrestamo { get; set; }
    }
}
