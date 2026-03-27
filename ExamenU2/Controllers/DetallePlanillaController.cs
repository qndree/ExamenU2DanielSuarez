using Microsoft.AspNetCore.Mvc;
using ExamenU2.Dtos.DetallesPlanilla;
using ExamenU2.Services.DetallesPlanilla;

namespace ExamenU2.Controllers
{
    [Route("api/detallesplanilla")]
    [ApiController]
    public class DetallePlanillaController : ControllerBase
    {
        private readonly IDetallePlanillaService _detallePlanillaService;

        public DetallePlanillaController(IDetallePlanillaService detallePlanillaService)
        {
            _detallePlanillaService = detallePlanillaService;
        }

        [HttpGet("planilla/{planillaId}")]
        public async Task<IActionResult> GetByPlanillaId(string planillaId)
        {
            var response = await _detallePlanillaService.GetByPlanillaIdAsync(planillaId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(string id)
        {
            var response = await _detallePlanillaService.GetOneByIdAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(DetallePlanillaCreateDto dto)
        {
            var response = await _detallePlanillaService.CreateAsync(dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, DetallePlanillaEditDto dto)
        {
            var response = await _detallePlanillaService.EditAsync(id, dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var response = await _detallePlanillaService.DeleteAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("empleado/{empleadoId}")]
        public async Task<IActionResult> GetByEmpleadoId(string empleadoId)
        {
            var response = await _detallePlanillaService.GetByEmpleadoIdAsync(empleadoId);
            return StatusCode(response.StatusCode, response);
        }
    }
}