using ExamenU2.Dtos.Common;
using ExamenU2.Dtos.DetallesPlanilla;

namespace ExamenU2.Services.DetallesPlanilla
{
    public interface IDetallePlanillaService
    {
        Task<ResponseDto<List<DetallePlanillaDto>>> GetByPlanillaIdAsync(string planillaId);
        Task<ResponseDto<DetallePlanillaDto>> GetOneByIdAsync(string id);
        Task<ResponseDto<DetallePlanillaDto>> CreateAsync(DetallePlanillaCreateDto dto);
        Task<ResponseDto<DetallePlanillaDto>> EditAsync(string id, DetallePlanillaEditDto dto);
        Task<ResponseDto<DetallePlanillaDto>> DeleteAsync(string id);
        Task<ResponseDto<List<DetallePlanillaDto>>> GetByEmpleadoIdAsync(string empleadoId);
    }
}