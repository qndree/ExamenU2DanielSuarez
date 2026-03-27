using System.ComponentModel.DataAnnotations;

namespace ExamenU2.Dtos.Planillas
{
    public class PlanillaCreateDto
    {
        [Display(Name = "Periodo")]
        [Required(ErrorMessage = "El {0} es requerido.")]
        public string Periodo { get; set; }

        public DateTime FechaPago { get; set; }
    }
}