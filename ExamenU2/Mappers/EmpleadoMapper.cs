using ExamenU2.Dtos.Empleados;
using ExamenU2.Entities;

namespace ExamenU2.Mappers
{
    public static class EmpleadoMapper
    {
        public static EmpleadoEntity CreateDtoToEntity(EmpleadoCreateDto dto)
        {
            return new EmpleadoEntity
            {
                Id = Guid.NewGuid().ToString(),
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Documento = dto.Documento,
                FechaContratacion = dto.FechaContratacion,
                Departamento = dto.Departamento,
                PuestoTrabajo = dto.PuestoTrabajo,
                SalarioBase = dto.SalarioBase,
                Activo = true,
            };
        }

        public static EmpleadoEntity EditDtoToEntity(EmpleadoEntity entity, EmpleadoEditDto dto)
        {
            entity.Nombre = dto.Nombre;
            entity.Apellido = dto.Apellido;
            entity.Documento = dto.Documento;
            entity.FechaContratacion = dto.FechaContratacion;
            entity.Departamento = dto.Departamento;
            entity.PuestoTrabajo = dto.PuestoTrabajo;
            entity.SalarioBase = dto.SalarioBase;

            return entity;
        }

        public static EmpleadoDto EntityToDto(EmpleadoEntity entity)
        {
            return new EmpleadoDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Apellido = entity.Apellido,
                Documento = entity.Documento,
                FechaContratacion = entity.FechaContratacion,
                Departamento = entity.Departamento,
                PuestoTrabajo = entity.PuestoTrabajo,
                SalarioBase = entity.SalarioBase,
                Activo = entity.Activo,
            };
        }

        public static List<EmpleadoDto> ListEntityToListDto(List<EmpleadoEntity> entities)
        {
            return entities.Select(e => EntityToDto(e)).ToList();
        }
    }
}