namespace SCG.UI.Web.Authorization
{
    public static class RoleNames
    {
        public const string Admin = "Administrador";
        public const string Commercial = "Comercial";
        public const string Operations = "Operacional";
        public static readonly string[] All = { Admin, Commercial, Operations };
    }

    public static class AuthorizationPolicies
    {
        public const string DashboardAccess = "DashboardAccess";
        public const string ClientsRead = "ClientsRead";
    }
}
