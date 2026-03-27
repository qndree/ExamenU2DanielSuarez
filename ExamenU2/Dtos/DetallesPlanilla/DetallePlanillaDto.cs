namespace ExamenU2.Dtos.DetallesPlanilla
{
    public class DetallePlanillaDto
    {
        public string Id { get; set; }
        public string PlanillaId { get; set; }
        public string Periodo { get; set; }
        public string EmpleadoId { get; set; }
        public string EmpleadoNombre { get; set; }
        public string EmpleadoApellido { get; set; }
        public decimal SalarioBase { get; set; }
        public decimal HorasExtra { get; set; }
        public decimal MontoHorasExtra { get; set; }
        public decimal Bonificaciones { get; set; }
        public decimal Deducciones { get; set; }
        public decimal SalarioNeto { get; set; }
        public string Comentarios { get; set; }
    }
}