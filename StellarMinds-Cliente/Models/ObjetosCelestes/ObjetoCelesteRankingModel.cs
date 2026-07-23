using StellarMinds_Cliente.Enum;

namespace StellarMinds_Cliente.Models.ObjetosCelestes
{
    public class ObjetoCelesteRankingModel
    {
        public string Nombre { get; set; }
        public TipoObjCeleste Tipo { get; set; }

        public int VecesObservado { get; set; }
    }
}
