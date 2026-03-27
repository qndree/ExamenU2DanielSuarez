using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ExamenU2.Entities
{
    [Table("planillas")]
    [Index(nameof(Periodo), IsUnique = true)]
    public class PlanillaEntity
    {
        [Key]
        [Column("id")]
        public string Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column("periodo")]
        public string Periodo { get; set; }

        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; }

        [Column("fecha_pago")]
        public DateTime FechaPago { get; set; }

        [StringLength(20)]
        [Column("estado")]
        public string Estado { get; set; }

        public virtual ICollection<DetallePlanillaEntity> DetallesPlanilla { get; set; }
    }
}