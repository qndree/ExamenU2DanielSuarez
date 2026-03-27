using Microsoft.EntityFrameworkCore;
using ExamenU2.Constants;
using ExamenU2.Database;
using ExamenU2.Dtos.Common;
using ExamenU2.Dtos.DetallesPlanilla;
using ExamenU2.Entities;
using ExamenU2.Mappers;

namespace ExamenU2.Services.DetallesPlanilla
{
    public class DetallePlanillaService : IDetallePlanillaService
    {
        private readonly ExamenDbContext _context;

        public DetallePlanillaService(ExamenDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseDto<List<DetallePlanillaDto>>> GetByPlanillaIdAsync(string planillaId)
        {
            var detalles = await _context.DetallesPlanilla
                .Include(d => d.Empleado)
                .Include(d => d.Planilla)
                .Where(d => d.PlanillaId == planillaId)
                .OrderBy(d => d.Empleado.Nombre)
                .ToListAsync();

            return new ResponseDto<List<DetallePlanillaDto>>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTERS_FOUND,
                Data = DetallePlanillaMapper.ListEntityToListDto(detalles),
            };
        }

        public async Task<ResponseDto<DetallePlanillaDto>> GetOneByIdAsync(string id)
        {
            var detalle = await _context.DetallesPlanilla
                .Include(d => d.Empleado)
                .Include(d => d.Planilla)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (detalle is null)
            {
                return new ResponseDto<DetallePlanillaDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                };
            }

            return new ResponseDto<DetallePlanillaDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Data = DetallePlanillaMapper.EntityToDto(detalle),
            };
        }

        public async Task<ResponseDto<DetallePlanillaDto>> CreateAsync(DetallePlanillaCreateDto dto)
        {
            if (dto.SalarioBase < 0 || dto.HorasExtra < 0 || dto.MontoHorasExtra < 0
                || dto.Bonificaciones < 0 || dto.Deducciones < 0)
            {
                return new ResponseDto<DetallePlanillaDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = HttpMessageResponse.INVALID_AMOUNTS,
                };
            }

            var entity = DetallePlanillaMapper.CreateDtoToEntity(dto);

            _context.DetallesPlanilla.Add(entity);
            await _context.SaveChangesAsync();

            var detalleCompleto = await _context.DetallesPlanilla
                .Include(d => d.Empleado)
                .Include(d => d.Planilla)
                .FirstOrDefaultAsync(d => d.Id == entity.Id);

            return new ResponseDto<DetallePlanillaDto>
            {
                StatusCode = HttpStatusCode.CREATED,
                Status = true,
                Message = HttpMessageResponse.REGISTER_CREATED,
                Data = DetallePlanillaMapper.EntityToDto(detalleCompleto),
            };
        }

        public async Task<ResponseDto<DetallePlanillaDto>> EditAsync(string id, DetallePlanillaEditDto dto)
        {
            var entity = await _context.DetallesPlanilla
                .Include(d => d.Empleado)
                .Include(d => d.Planilla)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (entity is null)
            {
                return new ResponseDto<DetallePlanillaDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                };
            }

            if (dto.SalarioBase < 0 || dto.HorasExtra < 0 || dto.MontoHorasExtra < 0
                || dto.Bonificaciones < 0 || dto.Deducciones < 0)
            {
                return new ResponseDto<DetallePlanillaDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = HttpMessageResponse.INVALID_AMOUNTS,
                };
            }

            DetallePlanillaMapper.EditDtoToEntity(entity, dto);

            _context.DetallesPlanilla.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<DetallePlanillaDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_UPDATED,
                Data = DetallePlanillaMapper.EntityToDto(entity),
            };
        }

        public async Task<ResponseDto<DetallePlanillaDto>> DeleteAsync(string id)
        {
            var entity = await _context.DetallesPlanilla.FirstOrDefaultAsync(d => d.Id == id);

            if (entity is null)
            {
                return new ResponseDto<DetallePlanillaDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                };
            }

            _context.DetallesPlanilla.Remove(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<DetallePlanillaDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_DELETED,
            };
        }

        public async Task<ResponseDto<List<DetallePlanillaDto>>> GetByEmpleadoIdAsync(string empleadoId)
        {
            var detalles = await _context.DetallesPlanilla
                .Include(d => d.Empleado)
                .Include(d => d.Planilla)
                .Where(d => d.EmpleadoId == empleadoId)
                .OrderByDescending(d => d.Planilla.FechaCreacion)
                .ToListAsync();

            return new ResponseDto<List<DetallePlanillaDto>>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTERS_FOUND,
                Data = DetallePlanillaMapper.ListEntityToListDto(detalles),
            };
        }
    }
}