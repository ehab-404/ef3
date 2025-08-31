using DBFirst.Data.Contexts;
using DBFirst.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DBFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region V11 DB First
            //using AppDbContext context = new AppDbContext();

            //Category category = new Category()
            //{
            //    CategoryName = "Hamada",
            //    Description = "Hamada"
            //};

            //context.Categories.Add(category);

            //context.SaveChanges();

            //var result = context.Categories.ToList();

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.CategoryName);
            //}
            #endregion

            #region V12 Run SQL Query
            //using AppDbContext context = new AppDbContext();

            //var result = context.Categories.ToList();

            //foreach (var category in result)
            //{
            //    Console.WriteLine(category.CategoryName);
            //}



            // Run SQL Query
            // 1. Select Statement: FromSqlRaw(), FromSqlInterPolated()
            //var result = context.Categories.FromSqlRaw("Select * From Categories");

            //foreach (var category in result)
            //{
            //    Console.WriteLine(category.CategoryName);
            //}


            //var result = context.Products.FromSqlRaw("Select * From Products Where UnitsInStock = 0");

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.ProductName);
            //}


            //int price = 10;
            //var result = context.Products.FromSqlRaw($"Select * From Products Where UnitPrice > {price}");

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.ProductName);
            //}


            //int price = 10;
            //var result = context.Products.FromSqlInterpolated($"Select * From Products Where UnitPrice > {price}");

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.ProductName);
            //}




            // 2. DML Statement [Update - Insert - Delete]: ExeCuteSqlRaw(), ExecuteSqlInterpolated()
            //context.Database.ExecuteSqlRaw("Update Products Set UnitsInStock = 40 Where ProductId = 1");
            //context.Database.ExecuteSqlInterpolated($"Update Products Set UnitsInStock = 40 Where ProductId = 1");
            #endregion
        }
    }
}
