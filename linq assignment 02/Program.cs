namespace linq_assignment_02
{
    internal class Program
    {
        static void Main(string[] args)
        { 
           

namespace LINQ.Helpers
    {
        public class StringCaseInsensitiveComparer : IComparer<string>
        {
            public int Compare(string? x, string? y)
            {
                return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}
public class Customer
{
    public string CustomerID { get; set; }
    public string CompanyName { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string Region { get; set; }
    public string PostalCode { get; set; }
    public string Country { get; set; }
    public string Phone { get; set; }
    public Order[] Orders { get; set; }
    public override string ToString() => $"{CustomerID} {CompanyName}\n{Address}\n{City}, {Region} {PostalCode} {Country}\n{Phone}";
}
public class Order
{
    public int OrderID { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal Total { get; set; }
    public override string ToString() => $"{OrderID}: {OrderDate:d} for {Total:C2}";
}

public class Student
{
    public string Name { get; set; }
    public int Grade { get; set; }
    public string Major { get; set; }
}