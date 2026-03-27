using Microsoft.EntityFrameworkCore;
using ExamenU2.Constants;
using ExamenU2.Database;
using ExamenU2.Dtos.Common;
using ExamenU2.Dtos.Empleados;
using ExamenU2.Entities;
using ExamenU2.Mappers;

namespace ExamenU2.Services.Empleados
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly ExamenDbContext _context;

        public EmpleadoService(ExamenDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseDto<List<EmpleadoDto>>> GetAllAsync()
        {
            var empleados = await _context.Empleados
                .OrderBy(e => e.Nombre)
                .ToListAsync();

            return new ResponseDto<List<EmpleadoDto>>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTERS_FOUND,
                Data = EmpleadoMapper.ListEntityToListDto(empleados),
            };
        }

        public async Task<ResponseDto<List<EmpleadoDto>>> GetActivosAsync()
        {
            var empleados = await _context.Empleados
                .Where(e => e.Activo)
                .OrderBy(e => e.Nombre)
                .ToListAsync();

            return new ResponseDto<List<EmpleadoDto>>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTERS_FOUND,
                Data = EmpleadoMapper.ListEntityToListDto(empleados),
            };
        }

        public async Task<ResponseDto<EmpleadoDto>> GetOneByIdAsync(string id)
        {
            var empleado = await _context.Empleados.FirstOrDefaultAsync(e => e.Id == id);

            if (empleado is null)
            {
                return new ResponseDto<EmpleadoDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                };
            }

            return new ResponseDto<EmpleadoDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Data = EmpleadoMapper.EntityToDto(empleado),
            };
        }

        public async Task<ResponseDto<EmpleadoDto>> CreateAsync(EmpleadoCreateDto dto)
        {
            var existeDocumento = await _context.Empleados
                .AnyAsync(e => e.Documento == dto.Documento);

            if (existeDocumento)
            {
                return new ResponseDto<EmpleadoDto>
                {
                    StatusCode = HttpStatusCode.CONFLICT,
                    Status = false,
                    Message = HttpMessageResponse.DUPLICATE_DOCUMENT,
                };
            }

            var entity = EmpleadoMapper.CreateDtoToEntity(dto);

            _context.Empleados.Add(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<EmpleadoDto>
            {
                StatusCode = HttpStatusCode.CREATED,
                Status = true,
                Message = HttpMessageResponse.REGISTER_CREATED,
                Data = EmpleadoMapper.EntityToDto(entity),
            };
        }

        public async Task<ResponseDto<EmpleadoDto>> EditAsync(string id, EmpleadoEditDto dto)
        {
            var entity = await _context.Empleados.FirstOrDefaultAsync(e => e.Id == id);

            if (entity is null)
            {
                return new ResponseDto<EmpleadoDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                };
            }

            var existeDocumento = await _context.Empleados
                .AnyAsync(e => e.Documento == dto.Documento && e.Id != id);

            if (existeDocumento)
            {
                return new ResponseDto<EmpleadoDto>
                {
                    StatusCode = HttpStatusCode.CONFLICT,
                    Status = false,
                    Message = HttpMessageResponse.DUPLICATE_DOCUMENT,
                };
            }

            EmpleadoMapper.EditDtoToEntity(entity, dto);

            _context.Empleados.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<EmpleadoDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_UPDATED,
                Data = EmpleadoMapper.EntityToDto(entity),
            };
        }

        public async Task<ResponseDto<EmpleadoDto>> DeleteAsync(string id)
        {
            var entity = await _context.Empleados.FirstOrDefaultAsync(e => e.Id == id);

            if (entity is null)
            {
                return new ResponseDto<EmpleadoDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                };
            }

            entity.Activo = false;

            _context.Empleados.Update(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<EmpleadoDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.EMPLOYEE_DEACTIVATED,
                Data = EmpleadoMapper.EntityToDto(entity),
            };
        }
    }
}