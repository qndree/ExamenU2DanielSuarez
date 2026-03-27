using ExamenU2.Dtos.DetallesPlanilla;
using ExamenU2.Entities;

namespace ExamenU2.Mappers
{
    public static class DetallePlanillaMapper
    {
        public static DetallePlanillaEntity CreateDtoToEntity(DetallePlanillaCreateDto dto)
        {
            return new DetallePlanillaEntity
            {
                Id = Guid.NewGuid().ToString(),
                PlanillaId = dto.PlanillaId,
                EmpleadoId = dto.EmpleadoId,
                SalarioBase = dto.SalarioBase,
                HorasExtra = dto.HorasExtra,
                MontoHorasExtra = dto.MontoHorasExtra,
                Bonificaciones = dto.Bonificaciones,
                Deducciones = dto.Deducciones,
                SalarioNeto = dto.SalarioBase + dto.MontoHorasExtra + dto.Bonificaciones - dto.Deducciones,
                Comentarios = dto.Comentarios,
            };
        }

        public static DetallePlanillaEntity EditDtoToEntity(DetallePlanillaEntity entity, DetallePlanillaEditDto dto)
        {
            entity.PlanillaId = dto.PlanillaId;
            entity.EmpleadoId = dto.EmpleadoId;
            entity.SalarioBase = dto.SalarioBase;
            entity.HorasExtra = dto.HorasExtra;
            entity.MontoHorasExtra = dto.MontoHorasExtra;
            entity.Bonificaciones = dto.Bonificaciones;
            entity.Deducciones = dto.Deducciones;
            entity.SalarioNeto = dto.SalarioBase + dto.MontoHorasExtra + dto.Bonificaciones - dto.Deducciones;
            entity.Comentarios = dto.Comentarios;

            return entity;
        }

        public static DetallePlanillaDto EntityToDto(DetallePlanillaEntity entity)
        {
            return new DetallePlanillaDto
            {
                Id = entity.Id,
                PlanillaId = entity.PlanillaId,
                Periodo = entity.Planilla?.Periodo,
                EmpleadoId = entity.EmpleadoId,
                EmpleadoNombre = entity.Empleado?.Nombre,
                EmpleadoApellido = entity.Empleado?.Apellido,
                SalarioBase = entity.SalarioBase,
                HorasExtra = entity.HorasExtra,
                MontoHorasExtra = entity.MontoHorasExtra,
                Bonificaciones = entity.Bonificaciones,
                Deducciones = entity.Deducciones,
                SalarioNeto = entity.SalarioNeto,
                Comentarios = entity.Comentarios,
            };
        }

        public static List<DetallePlanillaDto> ListEntityToListDto(List<DetallePlanillaEntity> entities)
        {
            return entities.Select(e => EntityToDto(e)).ToList();
        }
    }
}