using StellarMinds_Cliente.Enum;

namespace StellarMinds_Cliente.Models.ObjetosCelestes
{
    public class ObjetoCelesteModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public TipoObjCeleste Tipo { get; set; }
        public double MagnitudAparente { get; set; }
    }
}
