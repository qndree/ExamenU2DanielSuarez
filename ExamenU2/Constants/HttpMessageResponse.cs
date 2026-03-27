namespace ExamenU2.Constants
{
    public static class HttpMessageResponse
    {
        public const string REGISTER_NOT_FOUND = "Registro no encontrado";
        public const string REGISTER_FOUND = "Registro encontrado";
        public const string REGISTER_CREATED = "Registro creado correctamente";
        public const string REGISTER_UPDATED = "Registro editado correctamente";
        public const string REGISTER_DELETED = "Registro eliminado correctamente";
        public const string REGISTERS_FOUND = "Registros encontrados";
        public const string DUPLICATE_DOCUMENT = "Ya existe un empleado con ese número de documento";
        public const string DUPLICATE_PERIOD = "Ya existe una planilla para ese periodo";
        public const string CANNOT_DELETE_PAID = "No se puede eliminar una planilla con estado Pagada";
        public const string INVALID_AMOUNTS = "Los montos deben ser números positivos";
        public const string PAYROLL_GENERATED = "Planilla generada correctamente";
        public const string NO_ACTIVE_EMPLOYEES = "No hay empleados activos para generar la planilla";
        public const string EMPLOYEE_DEACTIVATED = "Empleado dado de baja correctamente";
    }
}