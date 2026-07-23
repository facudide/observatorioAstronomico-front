using StellarMinds_Cliente.Enum;

namespace StellarMinds_Cliente.Models.Usuarios
{
    public class UsuarioLogueadoModel
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public Rol Rol { get; set; }
        public string Token { get; set; }
    }
}
