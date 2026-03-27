using ExamenU2.Dtos.Common;
using ExamenU2.Dtos.Planillas;

namespace ExamenU2.Services.Planillas
{
    public interface IPlanillaService
    {
        Task<ResponseDto<List<PlanillaDto>>> GetAllAsync();
        Task<ResponseDto<PlanillaDto>> GetOneByIdAsync(string id);
        Task<ResponseDto<PlanillaDto>> CreateAsync(PlanillaCreateDto dto);
        Task<ResponseDto<PlanillaDto>> EditAsync(string id, PlanillaEditDto dto);
        Task<ResponseDto<PlanillaDto>> DeleteAsync(string id);
        Task<ResponseDto<List<PlanillaDto>>> GetByPeriodoAsync(string periodo);
        Task<ResponseDto<PlanillaDto>> UpdateEstadoAsync(string id, PlanillaEstadoDto dto);
        Task<ResponseDto<PlanillaDto>> GenerarAsync(PlanillaGenerarDto dto);
    }
}
