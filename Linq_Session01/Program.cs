using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Runtime.Intrinsics.Arm;
using System.Threading;
using static Linq_Session01.ListGenerators;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Linq_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01
            #region 1. Find all products that are out of stock.
            //var result = ProductList.Where(p => p.UnitsInStock == 0);
            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion
            #region 2. Find all products that are in stock and cost more than 3.00 per unit.
            //var result = ProductList.Where(p => p.UnitPrice > 3.00M);//.Select(p=>p.UnitsInStock);
            //foreach (var item in result)
            //    Console.WriteLine($"ProductName: {item.ProductName}\t\t\t\tUnitPrice: {item.UnitPrice}");

            #endregion
            #region 3. Returns digits whose name is shorter than their value.
            //String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var result = Arr.Where((digit,index)=>digit.Length<index);
            //foreach (var item in result)
            //    Console.WriteLine(item);


            #endregion
            #endregion

            #region Question 02
            #region 1. Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Count(n => n % 2 == 1);
            //Console.WriteLine(result);
            #endregion
            #region 2. Return a list of customers and how many orders each has.
            //var result = CustomerList.SelectMany(c=>c.Orders);
            //foreach (var item in result)
            //Console.WriteLine(item);
            #endregion
            #region 3. Return a list of categories and how many products each has
            //var result = ProductList.GroupBy(p => p.Category).Select(g => new { Category = g.Key, ProductsCount=g.Count()});
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category} - {item.ProductsCount}");
            //}
            #endregion
            #region 4. Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result=Arr.Sum(x => x);
            //Console.WriteLine(result);
            #endregion
            #region  5.Get the total number of characters of all words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //int totalCharacters = words.Sum(w => w.Length);
            //Console.WriteLine( totalCharacters);
            #endregion
            #region 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //int shortestLength = words.Min(w => w.Length);
            //Console.WriteLine($"The shortest word length is: {shortestLength}");
            #endregion
            #region 7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //int longestLength = words.Max(w => w.Length);

            //Console.WriteLine($"The longest word length is: {longestLength}");

            #endregion
            #region 8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //double averageLength = words.Average(w => w.Length);

            //Console.WriteLine($"The average word length is: {averageLength}");

            #endregion

            #endregion

            #region Question 03
            #region 1. Sort a list of products by name
            //var result = ProductList.OrderBy(p => p.ProductName);

            //foreach (var product in result)
            //{
            //    Console.WriteLine(product.ProductName);
            //}

            #endregion
            #region 2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(word => word, StringComparer.OrdinalIgnoreCase);

            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //}

            #endregion
            #region 3. Sort a list of products by units in stock from highest to lowest.
            //var result = ProductList.OrderByDescending(p => p.UnitsInStock);

            //foreach (var product in result)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitsInStock}");
            //}

            #endregion
            #region 4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.OrderBy(digit => digit.Length).ThenBy(digit => digit);        

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion
            #region 5.Sort first by-word length and then by a case -insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(w => w.Length) .ThenBy(w => w, StringComparer.OrdinalIgnoreCase); 
            //foreach (var word in result)
            //    Console.WriteLine(word);

            #endregion
            #region 6.Sort a list of products, first by category, and then by unit price, from highest to lowest.
            //  var result = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);   

            //  foreach (var product in result)
            //Console.WriteLine($"{product.Category} - {product.ProductName} - {product.UnitPrice}");


            #endregion
            #region 7.Sort first by-word length and then by a case -insensitive descending sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase); 

            //foreach (var word in result)
            //    Console.WriteLine(word);


            #endregion
            #region 8.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Arr.Where(d => d.Length > 1 && d[1] == 'i')   .Reverse();                         

            //foreach (var digit in result)
            //    Console.WriteLine(digit);


            #endregion
            #endregion

            #region Question 04
            #region 1. Return a sequence of just the names of a list of products
            //var result1 = ProductList.Select(p => p.ProductName);
            //foreach (var name in result1)
            //    Console.WriteLine(name);
            #endregion

            #region 2. Produce a sequence of uppercase and lowercase versions of each word (Anonymous Types)
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var result2 = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            //foreach (var item in result2)
            //    Console.WriteLine($"Upper: {item.Upper}, Lower: {item.Lower}");
            #endregion

            #region 3. Produce a sequence containing some properties of Products with UnitPrice renamed to Price
            //var result3 = ProductList.Select(p => new { p.ProductName, Price = p.UnitPrice, p.Category });
            //foreach (var item in result3)
            //    Console.WriteLine($"{item.ProductName} - {item.Category} - {item.Price}");
            #endregion

            #region 4. Determine if the value of int in an array matches their position
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result4 = Arr.Select((num, index) => new { Num = num, Index = index, Match = (num == index) });
            //foreach (var item in result4)
            //    Console.WriteLine($"Value: {item.Num}, Index: {item.Index}, Match: {item.Match}");
            #endregion

            #region 5. Returns all pairs of numbers from both arrays such that A < B
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var result5 = from a in numbersA
            //              from b in numbersB
            //              where a < b
            //              select new { A = a, B = b };
            //foreach (var pair in result5)
            //    Console.WriteLine($"A={pair.A}, B={pair.B}");
            #endregion

            #region 6. Select all orders where the order total is less than 500.00
            //var result6 = CustomerList.SelectMany(c => c.Orders)
            //                           .Where(o => o.Total < 500);
            //foreach (var order in result6)
            //    Console.WriteLine($"OrderID: {order.OrderID}, Total: {order.Total}");
            #endregion

            #region 7. Select all orders where the order was made in 1998 or later
            //var result7 = CustomerList.SelectMany(c => c.Orders)
            //                           .Where(o => o.OrderDate.Year >= 1998);
            //foreach (var order in result7)
            //    Console.WriteLine($"OrderID: {order.OrderID}, Date: {order.OrderDate}");
            #endregion
            #endregion


        }
    }
}
