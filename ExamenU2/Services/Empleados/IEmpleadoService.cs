using ExamenU2.Dtos.Common;
using ExamenU2.Dtos.Empleados;

namespace ExamenU2.Services.Empleados
{
    public interface IEmpleadoService
    {
        Task<ResponseDto<List<EmpleadoDto>>> GetAllAsync();
        Task<ResponseDto<List<EmpleadoDto>>> GetActivosAsync();
        Task<ResponseDto<EmpleadoDto>> GetOneByIdAsync(string id);
        Task<ResponseDto<EmpleadoDto>> CreateAsync(EmpleadoCreateDto dto);
        Task<ResponseDto<EmpleadoDto>> EditAsync(string id, EmpleadoEditDto dto);
        Task<ResponseDto<EmpleadoDto>> DeleteAsync(string id);
    }
}
