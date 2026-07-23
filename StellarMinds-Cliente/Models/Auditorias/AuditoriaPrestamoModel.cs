using StellarMinds_Cliente.Enums;

namespace StellarMinds_Cliente.Models.Auditorias
{
    public class AuditoriaPrestamoModel
    {
        public DateTime Fecha { get; set; }
        public int PrestamoID { get; set; }
        public int CoordinadorID { get; set; }
        public AccionPrestamo Accion { get; set; }
        public string CoordinadorNombre { get; set; }
        public string CoordinadorApellido { get; set; }
    }
}
