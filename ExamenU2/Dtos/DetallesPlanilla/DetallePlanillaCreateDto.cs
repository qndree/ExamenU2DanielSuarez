using System.ComponentModel.DataAnnotations;

namespace ExamenU2.Dtos.DetallesPlanilla
{
    public class DetallePlanillaCreateDto
    {
        [Required(ErrorMessage = "El Id de la planilla es requerido.")]
        public string PlanillaId { get; set; }

        [Required(ErrorMessage = "El Id del empleado es requerido.")]
        public string EmpleadoId { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El salario base debe ser un número positivo.")]
        public decimal SalarioBase { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Las horas extra deben ser un número positivo.")]
        public decimal HorasExtra { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El monto de horas extra debe ser un número positivo.")]
        public decimal MontoHorasExtra { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Las bonificaciones deben ser un número positivo.")]
        public decimal Bonificaciones { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Las deducciones deben ser un número positivo.")]
        public decimal Deducciones { get; set; }

        public string Comentarios { get; set; }
    }
}
