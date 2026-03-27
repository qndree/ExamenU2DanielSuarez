using Microsoft.AspNetCore.Mvc;
using ExamenU2.Dtos.Empleados;
using ExamenU2.Services.Empleados;

namespace ExamenU2.Controllers
{
    [Route("api/empleados")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly IEmpleadoService _empleadoService;

        public EmpleadoController(IEmpleadoService empleadoService)
        {
            _empleadoService = empleadoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _empleadoService.GetAllAsync();
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("activos")]
        public async Task<IActionResult> GetActivos()
        {
            var response = await _empleadoService.GetActivosAsync();
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(string id)
        {
            var response = await _empleadoService.GetOneByIdAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmpleadoCreateDto dto)
        {
            var response = await _empleadoService.CreateAsync(dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, EmpleadoEditDto dto)
        {
            var response = await _empleadoService.EditAsync(id, dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var response = await _empleadoService.DeleteAsync(id);
            return StatusCode(response.StatusCode, response);
        }
    }
}