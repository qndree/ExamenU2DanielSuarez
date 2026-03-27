using System.ComponentModel.DataAnnotations;

namespace ExamenU2.Dtos.Planillas
{
    public class PlanillaEstadoDto
    {
        [Required(ErrorMessage = "El estado es requerido.")]
        public string Estado { get; set; }
    }
}