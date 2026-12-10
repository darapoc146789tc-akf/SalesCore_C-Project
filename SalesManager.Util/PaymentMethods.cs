namespace SalesManager.Util
{
    public static class PaymentMethods
    {
        public const string Cash = "Cash";
        public const string Card = "Card";
        public const string GCash = "GCash";
        public const string BankTransfer = "Bank Transfer";

        public static readonly string[] All = { Cash, Card, GCash, BankTransfer };

        public static bool IsValid(string? method)
        {
            return method != null && All.Contains(method);
        }
    }
}
