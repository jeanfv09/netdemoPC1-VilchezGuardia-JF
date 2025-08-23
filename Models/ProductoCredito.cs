using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace netdemoPC1_VilchezGuardia_JF.Models
{
    [Table("ProductosCredito")]
    public class ProductoCredito
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string? Nombre { get; set; }

        [Required, Column(TypeName = "decimal(18,6)")]
        public decimal Tea { get; set; }

        [Required, Column(TypeName = "decimal(18,6)")]
        public decimal ComisionPct { get; set; }

        [Required]
        public int MinMeses { get; set; }

        [Required]
        public int MaxMeses { get; set; }
    }
}
