namespace Silogik.MAPS.Infrastructure.Persistence.Constants;

public static class StoredProcedures
{
    public static class Users
    {
        public const string Create = "sp_Users_Create";
        public const string GetByEmail = "sp_Users_GetByEmail";
        public const string Exists = "sp_Users_Exists";
    }
}