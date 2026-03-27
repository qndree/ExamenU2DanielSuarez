using ExamenU2.Dtos.DetallesPlanilla;

namespace ExamenU2.Dtos.Planillas
{
    public class PlanillaDto
    {
        public string Id { get; set; }
        public string Periodo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaPago { get; set; }
        public string Estado { get; set; }
        public List<DetallePlanillaDto> Detalles { get; set; }
    }
}