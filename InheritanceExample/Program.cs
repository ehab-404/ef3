using Demo.Contexts;
using InheritanceExample.Models;

namespace InheritanceExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region V02 Inheritance Example
            // 3 ways to generate schema
            // 1. TPC: Table per Class
            // 2. TPH: Table per Hierarchy
            // 3. TPCC: Table per Concrete Class

            //FullTimeEmployee emp1 = new FullTimeEmployee
            //{
            //    Name = "Ahmed Ali",
            //    Email = "ahmed.ali@example.com",
            //    Address = "Nasr City, Cairo",
            //    Salary = 12000
            //};

            //FullTimeEmployee emp2 = new FullTimeEmployee
            //{
            //    Name = "Mona Hassan",
            //    Email = "mona.hassan@example.com",
            //    Address = "Smouha, Alexandria",
            //    Salary = 10000
            //};

            //PartTimeEmployee emp3 = new PartTimeEmployee
            //{
            //    Name = "Omar Mahmoud",
            //    Email = "omar.mahmoud@example.com",
            //    Address = "Mansoura, Dakahlia",
            //    HourRate = 80,
            //    NumberOfHours = 60
            //};

            //PartTimeEmployee emp4 = new PartTimeEmployee
            //{
            //    Name = "Sara Youssef",
            //    Email = "sara.youssef@example.com",
            //    Address = "Tanta, Gharbia",
            //    HourRate = 75,
            //    NumberOfHours = 50
            //};

            //using (AppDbContext context = new AppDbContext())
            //{
            //    context.Employees.Add(emp1);
            //    context.Employees.Add(emp2);
            //    context.Employees.Add(emp3);
            //    context.Employees.Add(emp4);

            //    context.SaveChanges();

                //var result = context.Employees.OfType<FullTimeEmployee>();

                //foreach (var e in result)
                //{
                //    Console.WriteLine(e.Name);
                //}
            //}
            #endregion
        }
    }
}
