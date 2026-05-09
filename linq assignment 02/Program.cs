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
   


﻿using LINQ.Models;
using System.Diagnostics.Metrics;
using static LINQ.DataSources.Source;
namespace Assignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {    #region Question01
            //1. Get top 3 most expensive products 

            //var result = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
#endregion

#region Question02
//2.show page 2 of products, with page size = 5

//var result = ProductList.Skip(5).Take(5);
//foreach (var item in result)
//{
//    Console.WriteLine(item);
//} 
#endregion

#region Question03
//// 3.Take products from the list as long as Their UnitPrice is less than $25(list is ordered by price).

//var result = ProductList.TakeWhile(p => p.UnitPrice < 25);
//foreach (var item in result)
//{
//    Console.WriteLine(item);
//} 
#endregion
#region Question04
//// 4. Check if ALL products in the "Seafood" category are in stock 

//bool result = ProductList
//    .Where(p => p.Category == "Seafood")
//    .All(p => p.UnitsInStock > 0);

//Console.WriteLine(result); 
#endregion

#region Question05
//// 5Check if the ID list contains 9 int[] ids = { 3, 9, 13, 18 }; 

//int[] ids = { 3, 9, 13, 18 };
//bool result = ids.Contains(9);
//Console.WriteLine(result); 
#endregion

#region Question06
//// 6 Group all products by Category and print each group  with its product count.
//var result = ProductList.GroupBy(p => p.Category);
//foreach (var group in result)
//Console.WriteLine($"Category: {group.Key}, Count: {group.Count()}");

#endregion

#region Question07
//// 7 Group products by Category and project only product names  per group
//var result = ProductList.GroupBy(p => p.Category);
//foreach (var group in result)
//{
//    Console.WriteLine("============================================================");
//    Console.WriteLine($"Category: {group.Key}");
//    Console.WriteLine();

//    foreach (var name in group.Select(p => p.ProductName))
//        Console.WriteLine(name);
//} 
#endregion
#region Question08
//// 8. Find all categories that have MORE THAN 3 products 

//var result = ProductList.GroupBy(p => p.Category)
//                    .Where(g => g.Count() > 3)
//                    .Select(g => g.Key);
//foreach (var item in result)
//{
//    Console.WriteLine(item);
//} 
#endregion

#region Question09
//// 9 Using QUERY SYNTAX, group customers by Country, and for  each group select { Country, Count, TotalOrderValue }. 

//var result = from c in CustomerList
//             group c by c.Country into g
//             select new
//             {
//                 Country = g.Key,
//                 Count = g.Count(),
//                 TotalOrderValue = g.Sum(c => c.Orders != null
//                     ? c.Orders.Sum(o => o.Total)
//                     : 0)
//             };

//foreach (var item in result)
//{
//    Console.WriteLine(item);
//} 
#endregion

#region Question10
//// 10. Calculate the total number of units in stock across all products 

//var result = ProductList.Sum(p => p.UnitsInStock);
//Console.WriteLine($"Sum : {result} ");

#endregion

#region Question11
//// 11. Find the CHEAPEST and MOST EXPENSIVE product prices 

//var result_min = ProductList.Min(p => p.UnitPrice);
//Console.WriteLine($"CHEAPEST Product => {result_min}");
//var result_max = ProductList.Max(p => p.UnitPrice);
//Console.WriteLine($"MOST EXPENSIVE  Product => {result_max}"); 
#endregion

#region Question12
////// 12. Get a distinct list of all product categories 

//var result = ProductList.Select(p => p.Category).Distinct();
//foreach (var item in result)
//{
//    Console.WriteLine(item);
//} 
#endregion

#region Question13
//// 13 find product IDs that are in setA but NOT in setB 
//int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
//int[] setB = { 3, 6, 9, 12, 15, 13 };


//int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
//int[] setB = { 3, 6, 9, 12, 15, 13 };

//var result = setA.Except(setB);

//foreach (int i in result)
//{
//    Console.WriteLine(i);
//} 
#endregion

#region Questopn14
// 14. Find countries that  appear in list1 but NOT in list2 
//(case-insensitive). 
//string[] list1 = { "Germany", "France", "UK", "Spain" }; 
//string[] list2 = { "france", "SPAIN", "Italy" };


//string[] list1 = { "Germany", "France", "UK", "Spain" };
//string[] list2 = { "france", "SPAIN", "Italy" };
//var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
//foreach (var item in result)
//{
//    Console.WriteLine(item);
//}

#endregion
#region Question15
//// 15 . Build a Dictionary<int, Product> keyed by ProductID. Then retrieve and print the product with ID = 18.

//var result = ProductList.ToDictionary(p => p.ProductID);
//if (result.TryGetValue(18, out var value))
//Console.WriteLine(value.ProductName); 
#endregion

#region Question16
//// 16. Get the first product whose price is greater than $50. 

//var result = ProductList.FirstOrDefault(p => p.UnitPrice > 50);
//Console.WriteLine(result); 
#endregion

#region Question17
////// 17. Try to get the first product with a price > $500.  it returns null instead of throwing.

//var result = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
//Console.WriteLine(result);  
#endregion

#region Question18
////// 18. Generate a multiplication table row for 7 

//var result = Enumerable.Range(1, 10)
//                       .Select(x => $"7 x {x} = {7 * x}");

//Console.WriteLine($"multiplication table  for 7 ");
//Console.WriteLine();
//foreach (var row in result)
//    Console.WriteLine(row); 
#endregion

#region Question19
//// 19. Generate even numbers between 1 and 30. 

//var result = Enumerable.Range(1, 30)
//                       .Where(x => x % 2 == 0);
//Console.WriteLine("Even numbers between 1 and 30 :");
//foreach (var item in result)
//{
//    Console.WriteLine(item);
//} 
#endregion
             #region Question20
            //// 20 Concatenate the first 3 product names with the first  3 customer company names into a single sequence.

            //var result = ProductList.Take(3).Select(p => p.ProductName)
            //    .Concat(CustomerList.Take(3).Select(c => c.CompanyName));

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region Question21
            //// 21. Pair each product with a customer (by position)  and produce a string "ProductName sold to CompanyName".
            //var result = ProductList.Zip(CustomerList,
            //    (p, c) => $"ProductName: {p.ProductName} sold to ===> {c.CompanyName}");

            //foreach (var c in result)
            //{
            //    Console.WriteLine(c);
            //} 
            #endregion

        }
    }
}