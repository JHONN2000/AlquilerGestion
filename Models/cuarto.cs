using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlquilerGestion.Models
{
    [Table("cuarto")]
    public class cuarto
    {

        // ================================
        // PRIMARY KEY
        // ================================

        [Key]
        [Column("id_cuarto")]
        public int idCuarto { get; set; }



        // ================================
        // FOTO DEL CUARTO
        // Guarda la ruta o nombre de imagen
        // Ejemplo: cuarto1.jpg
        // ================================

        [Column("fotos")]
        public string? fotos { get; set; }



        // ================================
        // ESTADO DEL CUARTO
        // Por defecto SQL guarda "libre"
        // ================================

        [Column("estado")]
        public string estado { get; set; } = "libre";



        // ================================
        // PRECIO DEL ALQUILER
        // SQL: decimal(12,2)
        // Ejemplo: 500.50
        // ================================

        [Column("precio")]
        public decimal precio { get; set; }



        // ================================
        // FK DEL ADMINISTRADOR
        // El dueño del cuarto
        // ================================

        [Column("id_principal")]
        public int? idPrincipal { get; set; }


        // Relación:
        // Un administrador puede tener muchos cuartos


        [ForeignKey("idPrincipal")]
        public usuario? Usuario { get; set; }


        



        // ================================
        // FK DEL INQUILINO
        // Persona que ocupa el cuarto
        // ================================

        [Column("id_inquilino")]
        public int? idInquilino { get; set; }



        // Relación:
        // Un cuarto pertenece a un ocupante
       



        

        
    }
}