namespace Silogik.MAPS.Infrastructure.Persistence.Constants;

public static class StoredProcedures
{
    public static class Users
    {
        public const string Create = "sp_Users_Create";
        public const string GetByEmail = "sp_Users_GetByEmail";
        public const string GetById = "sp_Users_GetById";
        public const string Exists = "sp_Users_Exists";
    }

    public static class SolicitudPrestamo
    {
        public const string Add = "sp_solicitud_prestamo_add";
        public const string Update = "sp_solicitud_prestamo_update";
        public const string GetById = "sp_solicitud_prestamo_getbyid";
        public const string GetByUser = "sp_solicitud_prestamo_getbyuser";
    }
}