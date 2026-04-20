namespace StockApiGTC.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    public class AdminOnly : Attribute
    {
    }
}
