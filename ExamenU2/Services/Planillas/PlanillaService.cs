using Microsoft.EntityFrameworkCore;
using ExamenU2.Constants;
using ExamenU2.Database;
using ExamenU2.Dtos.Common;
using ExamenU2.Dtos.Planillas;
using ExamenU2.Entities;
using ExamenU2.Mappers;

namespace ExamenU2.Services.Planillas
{
    public class PlanillaService : IPlanillaService
    {
        private readonly ExamenDbContext _context;

        public PlanillaService(ExamenDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseDto<List<PlanillaDto>>> GetAllAsync()
        {
            var planillas = await _context.Planillas
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();

            return new ResponseDto<List<PlanillaDto>>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTERS_FOUND,
                Data = PlanillaMapper.ListEntityToListDto(planillas),
            };
        }

        public async Task<ResponseDto<PlanillaDto>> GetOneByIdAsync(string id)
        {
            var planilla = await _context.Planillas
                .Include(p => p.DetallesPlanilla)
                    .ThenInclude(d => d.Empleado)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (planilla is null)
            {
                return new ResponseDto<PlanillaDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                };
            }

            return new ResponseDto<PlanillaDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Data = PlanillaMapper.EntityToDto(planilla, includeDetails: true),
            };
        }

        public async Task<ResponseDto<PlanillaDto>> CreateAsync(PlanillaCreateDto dto)
        {
            var existePeriodo = await _context.Planillas
                .AnyAsync(p => p.Periodo == dto.Periodo);

            if (existePeriodo)
            {
                return new ResponseDto<PlanillaDto>
                {
                    StatusCode = HttpStatusCode.CONFLICT,
                    Status = false,
                    Message = HttpMessageResponse.DUPLICATE_PERIOD,
                };
            }

            var entity = PlanillaMapper.CreateDtoToEntity(dto);

            _context.Planillas.Add(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<PlanillaDto>
            {
                StatusCode = HttpStatusCode.CREATED,
                Status = true,
                Message = HttpMessageResponse.REGISTER_CREATED,
                Data = PlanillaMapper.EntityToDto(entity),
            };
        }

        public async Task<ResponseDto<PlanillaDto>> EditAsync(string id, PlanillaEditDto dto)
        {
            var entity = await _context.Planillas.FirstOrDefaultAsync(p => p.Id == id);

            if (entity is null)
            {
                return new ResponseDto<PlanillaDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                };
            }

            var existePeriodo = await _context.Planillas
                .AnyAsync(p => p.Periodo == dto.Periodo && p.Id != id);

            if (existePeriodo)
            {
                return new ResponseDto<PlanillaDto>
                {
                    StatusCode = HttpStatusCode.CONFLICT,
                    Status = false,
                    Message = HttpMessageResponse.DUPLICATE_PERIOD,
                };
            }

            PlanillaMapper.EditDtoToEntity(entity, dto);

            _context.Planillas.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<PlanillaDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_UPDATED,
                Data = PlanillaMapper.EntityToDto(entity),
            };
        }

        public async Task<ResponseDto<PlanillaDto>> DeleteAsync(string id)
        {
            var entity = await _context.Planillas
                .Include(p => p.DetallesPlanilla)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (entity is null)
            {
                return new ResponseDto<PlanillaDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                };
            }

            if (entity.Estado == "Pagada")
            {
                return new ResponseDto<PlanillaDto>
                {
                    StatusCode = HttpStatusCode.CONFLICT,
                    Status = false,
                    Message = HttpMessageResponse.CANNOT_DELETE_PAID,
                };
            }

            if (entity.DetallesPlanilla != null && entity.DetallesPlanilla.Any())
            {
                _context.DetallesPlanilla.RemoveRange(entity.DetallesPlanilla);
            }

            _context.Planillas.Remove(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<PlanillaDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_DELETED,
            };
        }

        public async Task<ResponseDto<List<PlanillaDto>>> GetByPeriodoAsync(string periodo)
        {
            var planillas = await _context.Planillas
                .Where(p => p.Periodo.Contains(periodo))
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();

            return new ResponseDto<List<PlanillaDto>>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTERS_FOUND,
                Data = PlanillaMapper.ListEntityToListDto(planillas),
            };
        }

        public async Task<ResponseDto<PlanillaDto>> UpdateEstadoAsync(string id, PlanillaEstadoDto dto)
        {
            var entity = await _context.Planillas.FirstOrDefaultAsync(p => p.Id == id);

            if (entity is null)
            {
                return new ResponseDto<PlanillaDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                };
            }

            entity.Estado = dto.Estado;

            _context.Planillas.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<PlanillaDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_UPDATED,
                Data = PlanillaMapper.EntityToDto(entity),
            };
        }

        public async Task<ResponseDto<PlanillaDto>> GenerarAsync(PlanillaGenerarDto dto)
        {
            var monthNames = new[] { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
                "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };

            string periodo = !string.IsNullOrEmpty(dto?.Periodo)
                ? dto.Periodo
                : $"{monthNames[DateTime.Now.Month - 1]} {DateTime.Now.Year}";

            DateTime fechaPago = dto?.FechaPago ?? DateTime.Now;

            var existePeriodo = await _context.Planillas
                .AnyAsync(p => p.Periodo == periodo);

            if (existePeriodo)
            {
                return new ResponseDto<PlanillaDto>
                {
                    StatusCode = HttpStatusCode.CONFLICT,
                    Status = false,
                    Message = HttpMessageResponse.DUPLICATE_PERIOD,
                };
            }

            var empleadosActivos = await _context.Empleados
                .Where(e => e.Activo)
                .ToListAsync();

            if (!empleadosActivos.Any())
            {
                return new ResponseDto<PlanillaDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = HttpMessageResponse.NO_ACTIVE_EMPLOYEES,
                };
            }

            var planilla = new PlanillaEntity
            {
                Id = Guid.NewGuid().ToString(),
                Periodo = periodo,
                FechaCreacion = DateTime.Now,
                FechaPago = fechaPago,
                Estado = "Pendiente",
            };

            _context.Planillas.Add(planilla);
            await _context.SaveChangesAsync();

            var detalles = empleadosActivos.Select(e => new DetallePlanillaEntity
            {
                Id = Guid.NewGuid().ToString(),
                PlanillaId = planilla.Id,
                EmpleadoId = e.Id,
                SalarioBase = e.SalarioBase,
                HorasExtra = 0,
                MontoHorasExtra = 0,
                Bonificaciones = 0,
                Deducciones = 0,
                SalarioNeto = e.SalarioBase,
                Comentarios = "",
            }).ToList();

            _context.DetallesPlanilla.AddRange(detalles);
            await _context.SaveChangesAsync();

            var planillaCompleta = await _context.Planillas
                .Include(p => p.DetallesPlanilla)
                    .ThenInclude(d => d.Empleado)
                .FirstOrDefaultAsync(p => p.Id == planilla.Id);

            return new ResponseDto<PlanillaDto>
            {
                StatusCode = HttpStatusCode.CREATED,
                Status = true,
                Message = HttpMessageResponse.PAYROLL_GENERATED,
                Data = PlanillaMapper.EntityToDto(planillaCompleta, includeDetails: true),
            };
        }
    }
}
