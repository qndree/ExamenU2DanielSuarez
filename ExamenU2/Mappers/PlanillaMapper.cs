using ExamenU2.Dtos.DetallesPlanilla;
using ExamenU2.Dtos.Planillas;
using ExamenU2.Entities;

namespace ExamenU2.Mappers
{
    public static class PlanillaMapper
    {
        public static PlanillaEntity CreateDtoToEntity(PlanillaCreateDto dto)
        {
            return new PlanillaEntity
            {
                Id = Guid.NewGuid().ToString(),
                Periodo = dto.Periodo,
                FechaCreacion = DateTime.Now,
                FechaPago = dto.FechaPago,
                Estado = "Pendiente",
            };
        }

        public static PlanillaEntity EditDtoToEntity(PlanillaEntity entity, PlanillaEditDto dto)
        {
            entity.Periodo = dto.Periodo;
            entity.FechaPago = dto.FechaPago;

            return entity;
        }

        public static PlanillaDto EntityToDto(PlanillaEntity entity, bool includeDetails = false)
        {
            var dto = new PlanillaDto
            {
                Id = entity.Id,
                Periodo = entity.Periodo,
                FechaCreacion = entity.FechaCreacion,
                FechaPago = entity.FechaPago,
                Estado = entity.Estado,
            };

            if (includeDetails && entity.DetallesPlanilla != null)
            {
                dto.Detalles = entity.DetallesPlanilla
                    .Select(d => DetallePlanillaMapper.EntityToDto(d))
                    .ToList();
            }

            return dto;
        }

        public static List<PlanillaDto> ListEntityToListDto(List<PlanillaEntity> entities)
        {
            return entities.Select(e => EntityToDto(e)).ToList();
        }
    }
}






