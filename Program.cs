using System;
using System.Collections.Generic;
using System.Linq;

namespace __Linq_Session_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Sample Data

            List<Product> ProductList = new List<Product>()
            {
                new Product{ ProductID=1, ProductName="Chai", Category="Beverages", UnitPrice=18, UnitsInStock=10 },
                new Product{ ProductID=2, ProductName="Chang", Category="Beverages", UnitPrice=40, UnitsInStock=0 },
                new Product{ ProductID=3, ProductName="Ikura", Category="Seafood", UnitPrice=60, UnitsInStock=5 },
                new Product{ ProductID=4, ProductName="Konbu", Category="Seafood", UnitPrice=20, UnitsInStock=2 },
                new Product{ ProductID=5, ProductName="Tofu", Category="Food", UnitPrice=10, UnitsInStock=50 },
                new Product{ ProductID=6, ProductName="Pavlova", Category="Dessert", UnitPrice=45, UnitsInStock=3 },
                new Product{ ProductID=7, ProductName="Alice Mutton", Category="Food", UnitPrice=80, UnitsInStock=1 },
            };

            List<Customer> CustomerList = new List<Customer>()
            {
                new Customer{ CompanyName="ABC", Country="Germany", Orders=new List<Order>{ new Order{Total=100}, new Order{Total=50} } },
                new Customer{ CompanyName="XYZ", Country="France", Orders=new List<Order>{ new Order{Total=200} } },
                new Customer{ CompanyName="QWE", Country="Germany", Orders=new List<Order>{ new Order{Total=300} } },
                new Customer{ CompanyName="RTY", Country="UK", Orders=new List<Order>{ new Order{Total=150} } },
            };

            #endregion

            #region Q1
            var q1 = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
            Console.WriteLine("Q1:");
            foreach (var p in q1) Console.WriteLine(p.ProductName);
            #endregion

            #region Q2
            var q2 = ProductList.Skip(5).Take(5);
            Console.WriteLine("\nQ2:");
            foreach (var p in q2) Console.WriteLine(p.ProductName);
            #endregion

            #region Q3
            var q3 = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
            Console.WriteLine("\nQ3:");
            foreach (var p in q3) Console.WriteLine(p.ProductName);
            #endregion

            #region Q4
            var q4 = ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            Console.WriteLine($"\nQ4: {q4}");
            #endregion

            #region Q5
            int[] ids = { 3, 9, 13, 18 };
            var q5 = ids.Contains(9);
            Console.WriteLine($"\nQ5: {q5}");
            #endregion

            #region Q6
            var q6 = ProductList.GroupBy(p => p.Category)
                .Select(g => new { g.Key, Count = g.Count() });
            Console.WriteLine("\nQ6:");
            foreach (var g in q6) Console.WriteLine($"{g.Key} - {g.Count}");
            #endregion

            #region Q7
            var q7 = ProductList.GroupBy(p => p.Category)
                .Select(g => new { g.Key, Names = g.Select(p => p.ProductName) });
            Console.WriteLine("\nQ7:");
            foreach (var g in q7)
            {
                Console.WriteLine(g.Key);
                foreach (var name in g.Names) Console.WriteLine($"  {name}");
            }
            #endregion

            #region Q8
            var q8 = ProductList.GroupBy(p => p.Category)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key);
            Console.WriteLine("\nQ8:");
            foreach (var c in q8) Console.WriteLine(c);
            #endregion

            #region Q9
            var q9 = from c in CustomerList
                     group c by c.Country into g
                     select new
                     {
                         Country = g.Key,
                         Count = g.Count(),
                         Total = g.Sum(c => c.Orders.Sum(o => o.Total))
                     };
            Console.WriteLine("\nQ9:");
            foreach (var g in q9)
                Console.WriteLine($"{g.Country} - {g.Count} - {g.Total}");
            #endregion

            #region Q10
            var q10 = ProductList.Sum(p => p.UnitsInStock);
            Console.WriteLine($"\nQ10: {q10}");
            #endregion

            #region Q11
            var min = ProductList.Min(p => p.UnitPrice);
            var max = ProductList.Max(p => p.UnitPrice);
            Console.WriteLine($"\nQ11: Min={min}, Max={max}");
            #endregion

            #region Q12
            var q12 = ProductList.Select(p => p.Category).Distinct();
            Console.WriteLine("\nQ12:");
            foreach (var c in q12) Console.WriteLine(c);
            #endregion

            #region Q13
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var q13 = setA.Except(setB);
            Console.WriteLine("\nQ13:");
            foreach (var n in q13) Console.WriteLine(n);
            #endregion

            #region Q14
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            var q14 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("\nQ14:");
            foreach (var c in q14) Console.WriteLine(c);
            #endregion

            #region Q15
            var dict = ProductList.ToDictionary(p => p.ProductID);
            Console.WriteLine($"\nQ15: {dict[3].ProductName}");
            #endregion

            #region Q16
            var q16 = ProductList.First(p => p.UnitPrice > 50);
            Console.WriteLine($"\nQ16: {q16.ProductName}");
            #endregion

            #region Q17
            var q17 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            Console.WriteLine($"\nQ17: {(q17 == null ? "Not Found" : q17.ProductName)}");
            #endregion

            #region Q18
            var q18 = Enumerable.Range(1, 10).Select(x => 7 * x);
            Console.WriteLine("\nQ18:");
            foreach (var n in q18) Console.WriteLine(n);
            #endregion

            #region Q19
            var q19 = Enumerable.Range(1, 30).Where(x => x % 2 == 0);
            Console.WriteLine("\nQ19:");
            foreach (var n in q19) Console.WriteLine(n);
            #endregion

            #region Q20
            var q20 = ProductList.Select(p => p.ProductName).Take(3)
                .Concat(CustomerList.Select(c => c.CompanyName).Take(3));
            Console.WriteLine("\nQ20:");
            foreach (var x in q20) Console.WriteLine(x);
            #endregion

            #region Q21
            var q21 = ProductList.Zip(CustomerList,
                (p, c) => $"{p.ProductName} sold to {c.CompanyName}");
            Console.WriteLine("\nQ21:");
            foreach (var x in q21) Console.WriteLine(x);
            #endregion
        }
    }

}