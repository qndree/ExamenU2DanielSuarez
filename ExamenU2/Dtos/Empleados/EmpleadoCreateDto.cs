using System.ComponentModel.DataAnnotations;

namespace ExamenU2.Dtos.Empleados
{
    public class EmpleadoCreateDto
    {
        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El {0} es requerido.")]
        [StringLength(100, ErrorMessage = "El {0} debe tener entre {2} y {1} caracteres.", MinimumLength = 2)]
        public string Nombre { get; set; }

        [Display(Name = "Apellido")]
        [Required(ErrorMessage = "El {0} es requerido.")]
        [StringLength(100, ErrorMessage = "El {0} debe tener entre {2} y {1} caracteres.", MinimumLength = 2)]
        public string Apellido { get; set; }

        [Display(Name = "Documento")]
        [Required(ErrorMessage = "El {0} es requerido.")]
        [StringLength(20, ErrorMessage = "El {0} debe tener máximo {1} caracteres.")]
        public string Documento { get; set; }

        public DateTime FechaContratacion { get; set; }

        public string Departamento { get; set; }

        public string PuestoTrabajo { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El salario base debe ser un número positivo.")]
        public decimal SalarioBase { get; set; }
    }
}