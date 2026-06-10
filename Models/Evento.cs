using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiConciertos.Models
{
    [Table("Eventos")]
    public class Evento
    {
        [Key]
        [Column("IdEvento")]
        public int IdEvento { get; set; }

        [Required]
        [Column("Nombre")]
        [StringLength(50)]
        public string Nombre { get; set; } = null!;

        [Required]
        [Column("Artista")]
        [StringLength(50)]
        public string Artista { get; set; } = null!;

        [Column("IdCategoria")]
        public int IdCategoria { get; set; }

        [Required]
        [Column("Imagen")]
        [StringLength(1000)]
        public string Imagen { get; set; } = null!;

        [ForeignKey("IdCategoria")]
        public CategoriaEvento CategoriaEvento { get; set; } = null!;
    }
}
