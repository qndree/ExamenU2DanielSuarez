using Microsoft.AspNetCore.Mvc;
using ExamenU2.Dtos.Planillas;
using ExamenU2.Services.Planillas;

namespace ExamenU2.Controllers
{
    [Route("api/planillas")]
    [ApiController]
    public class PlanillaController : ControllerBase
    {
        private readonly IPlanillaService _planillaService;

        public PlanillaController(IPlanillaService planillaService)
        {
            _planillaService = planillaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _planillaService.GetAllAsync();
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(string id)
        {
            var response = await _planillaService.GetOneByIdAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PlanillaCreateDto dto)
        {
            var response = await _planillaService.CreateAsync(dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, PlanillaEditDto dto)
        {
            var response = await _planillaService.EditAsync(id, dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var response = await _planillaService.DeleteAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("periodo/{periodo}")]
        public async Task<IActionResult> GetByPeriodo(string periodo)
        {
            var response = await _planillaService.GetByPeriodoAsync(periodo);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> UpdateEstado(string id, PlanillaEstadoDto dto)
        {
            var response = await _planillaService.UpdateEstadoAsync(id, dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("generar")]
        public async Task<IActionResult> Generar(PlanillaGenerarDto dto)
        {
            var response = await _planillaService.GenerarAsync(dto);
            return StatusCode(response.StatusCode, response);
        }
    }
}