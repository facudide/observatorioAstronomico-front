using System.ComponentModel.DataAnnotations;

namespace StellarMinds_Cliente.Models.Usuarios
{
    public class UsuarioAltaModel
    {

        [Required(ErrorMessage = "Se debe ingresar un nombre")]
        public string Nombre { get; set; }


        [Required(ErrorMessage = "Se debe ingresar un apellido")]
        public string Apellido { get; set; }


        [Required(ErrorMessage = "Se debe ingresar un rol")]
        [Range(0, int.MaxValue, ErrorMessage = "El ID del rol debe ser valido")]
        public int Rol { get; set; }


        [Required(ErrorMessage = "Se debe ingresar una calle")]
        public string Calle { get; set; }


        [Required(ErrorMessage = "Se debe ingresar una esquina")]
        public string Esquina { get; set; }


        [Required(ErrorMessage = "Se debe ingresar un número")]
        public int Numero { get; set; }


        [Required(ErrorMessage = "Se debe ingresar un teléfono")]
        [RegularExpression(@"^\d{8,9}$", ErrorMessage = "El teléfono debe tener 8 o 9 dígitos")]
        public string Telefono { get; set; }


        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        public string Username { get; set; }


        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(30, MinimumLength = 8, ErrorMessage = "La contraseña debe tener un mínimo de 8 caracteres")]
        public string Password { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "El email no es válido")]
        public string Email { get; set; }

    }
}
