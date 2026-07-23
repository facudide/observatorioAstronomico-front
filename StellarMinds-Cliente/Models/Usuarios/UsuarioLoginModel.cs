using System.ComponentModel.DataAnnotations;

namespace StellarMinds_Cliente.Models.Usuarios
{
    public class UsuarioLoginModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo no puede estar vacio")]
        public string Username { get; set; }


        [Required(ErrorMessage = "Este campo es obligatorio")]
        [StringLength(30, MinimumLength = 8, ErrorMessage = "La contraseña debe tener almenos 8 caracteres.")]
        public string Password { get; set; }
    }

}

