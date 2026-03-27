using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamenU2.Entities
{
    [Table("detalles_planilla")]
    public class DetallePlanillaEntity
    {
        [Key]
        [Column("id")]
        public string Id { get; set; }

        [Column("planilla_id")]
        [Required]
        public string PlanillaId { get; set; }

        [ForeignKey(nameof(PlanillaId))]
        public virtual PlanillaEntity Planilla { get; set; }

        [Column("empleado_id")]
        [Required]
        public string EmpleadoId { get; set; }

        [ForeignKey(nameof(EmpleadoId))]
        public virtual EmpleadoEntity Empleado { get; set; }

        [Column("salario_base")]
        public decimal SalarioBase { get; set; }

        [Column("horas_extra")]
        public decimal HorasExtra { get; set; }

        [Column("monto_horas_extra")]
        public decimal MontoHorasExtra { get; set; }

        [Column("bonificaciones")]
        public decimal Bonificaciones { get; set; }

        [Column("deducciones")]
        public decimal Deducciones { get; set; }

        [Column("salario_neto")]
        public decimal SalarioNeto { get; set; }

        [StringLength(500)]
        [Column("comentarios")]
        public string Comentarios { get; set; }
    }
}