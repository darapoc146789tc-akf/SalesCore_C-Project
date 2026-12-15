namespace SalesManager.Util
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Manager = "Manager";
        public static bool CanReverseSales(string role) => role is Admin or Manager;
        public const string Cashier = "Cashier";
    }
}
