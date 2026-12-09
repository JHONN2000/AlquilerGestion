using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlquilerGestion.Models
{
    [Table("usuario")]
    public class usuario
    {

        // Llave primaria
        [Key]
        [Column("id_principal")]
        public int idPrincipal { get; set; }


        [Column("nombre")]
        public string nombre { get; set; } = "";

        // Número de carnet del administrador
        [Required]
        [Column("numero_carnet")]
        public string numeroCarnet { get; set; } = "";


        // Puede estar vacío
        [Column("numero_celular")]
        public string? numeroCelular { get; set; }


        // Contraseña
        [Required]
        [Column("contrasena")]
        public string contrasena { get; set; } = "";



        // ====================================
        // RELACIÓN:
        // Un usuario administrador puede tener
        // muchos cuartos
        // ====================================

        public ICollection<cuarto> cuartos { get; set; }
            = new List<cuarto>();

    }
}