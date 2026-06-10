using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiConciertos.Models
{
    [Table("CategoriaEvento")]
    public class CategoriaEvento
    {
        [Key]
        [Column("IdCategoria")]
        public int IdCategoria { get; set; }

        [Required]
        [Column("Nombre")]
        [StringLength(20)]
        public string Nombre { get; set; } = null!;
    }
}
