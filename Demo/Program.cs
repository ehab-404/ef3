using Demo.Contexts;
using Demo.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region V01 Revision
            //using (AppDbContext db = new AppDbContext())
            //{
            //    // CRUD
            //}
            #endregion

            #region V04 Loading Navigational Property
            //var departments = new List<Department>()
            //{
            //    new() {Name = "HR"},
            //    new() {Name = "PR"},
            //    new() {Name = "IT"}
            //};

            //var employees = new List<Employee>
            //{
            //    new Employee
            //    {
            //        Name = "Ahmed Ali",
            //        Salary = 12000,
            //        Age = 30,
            //        Address = "Nasr City, Cairo",
            //        DepartmentId = 100
            //    },
            //    new Employee
            //    {
            //        Name = "Mona Hassan",
            //        Salary = 15000,
            //        Age = 28,
            //        Address = "Smouha, Alexandria",
            //        DepartmentId = 200
            //    },
            //    new Employee
            //    {
            //        Name = "Omar Mahmoud",
            //        Salary = 10000,
            //        Age = 26,
            //        Address = "Mansoura, Dakahlia",
            //        DepartmentId = 200
            //    },
            //    new Employee
            //    {
            //        Name = "Sara Youssef",
            //        Salary = 11000,
            //        Age = 32,
            //        Address = "Tanta, Gharbia",
            //        DepartmentId = 300
            //    },
            //    new Employee
            //    {
            //        Name = "Hany Ibrahim",
            //        Salary = 9500,
            //        Age = 27,
            //        Address = "Heliopolis, Cairo",
            //        DepartmentId = 100
            //    }
            //};

            //using (AppDbContext context = new AppDbContext())
            //{
            //context.Departments.AddRange(departments);
            //context.SaveChanges();

            //context.Employees.AddRange(employees);
            //context.SaveChanges();


            //var emp = context.Employees.FirstOrDefault(e => e.Id == 10);

            //Console.WriteLine(emp?.Id ?? 0);
            //Console.WriteLine(emp?.Name ?? "NA");
            //Console.WriteLine(emp?.Address ?? "NA");
            //Console.WriteLine(emp?.Salary ?? 00f);
            //Console.WriteLine(emp?.DepartmentId ?? 0);
            //Console.WriteLine(emp?.Department?.Name ?? "NA");


            //var department = context.Departments.FirstOrDefault(d => d.Id == 100);

            //foreach (var item in department.Employees)
            //{
            //    Console.WriteLine(item.Name);
            //}


            // NOTE: Ef core doesn't load any navigational property [By default]

            // Ef Core Load Navigational property By:
            // 1. Explicit Loading
            // 2. Eager Loading
            // 3. Lazy Loading
            //}
            #endregion

            #region V05 Explicit Loading
            //using AppDbContext context = new AppDbContext();

            //var emp = context.Employees.FirstOrDefault(e => e.Id == 10);

            //context.Entry(emp).Reference("Department").Load();
            //context.Entry(emp).Reference(nameof(Employee.Department)).Load();
            //context.Entry(emp).Reference(e => e.Department).Load();

            //Console.WriteLine(emp?.Id ?? 0);
            //Console.WriteLine(emp?.Name ?? "NA");
            //Console.WriteLine(emp?.Address ?? "NA");
            //Console.WriteLine(emp?.Salary ?? 00f);
            //Console.WriteLine(emp?.DepartmentId ?? 0);
            //Console.WriteLine(emp?.Department?.Name ?? "NA");



            //var department = context.Departments.FirstOrDefault(d => d.Id == 100);

            //context.Entry(department).Collection(d => d.Employees).Load();


            //foreach (var item in department.Employees)
            //{
            //    Console.WriteLine(item.Name);
            //}
            #endregion

            #region V06 Eager Loading
            //using AppDbContext context = new AppDbContext();

            //var emp = context.Employees.Include(e => e.Department).FirstOrDefault(e => e.Id == 10);

            //Console.WriteLine(emp?.Id ?? 0);
            //Console.WriteLine(emp?.Name ?? "NA");
            //Console.WriteLine(emp?.Address ?? "NA");
            //Console.WriteLine(emp?.Salary ?? 00f);
            //Console.WriteLine(emp?.DepartmentId ?? 0);
            //Console.WriteLine(emp?.Department?.Name ?? "NA");



            //var department = context.Departments.Include(d => d.Employees).FirstOrDefault(d => d.Id == 100);

            //foreach (var item in department.Employees)
            //{
            //    Console.WriteLine(item.Name);
            //}
            #endregion

            #region V07 Lazy Loading
            // 1. Install Package Proxies
            // 2. Update OnConfiguring(), Use UseLAzyLoadingProxies
            // 3. Make all Entities public
            // 4. Make all navigational properties virtual


            //using AppDbContext context = new AppDbContext();

            //var emp = context.Employees.FirstOrDefault(e => e.Id == 10);

            //Console.WriteLine(emp?.Id ?? 0);
            //Console.WriteLine(emp?.Name ?? "NA");
            //Console.WriteLine(emp?.Address ?? "NA");
            //Console.WriteLine(emp?.Salary ?? 00f);
            //Console.WriteLine(emp?.DepartmentId ?? 0);
            //Console.WriteLine(emp?.Department?.Name ?? "NA");



            //var department = context.Departments.FirstOrDefault(d => d.Id == 100);

            //foreach (var item in department.Employees)
            //{
            //    Console.WriteLine(item.Name);
            //}
            #endregion

            #region V08 Join Operator
            //using AppDbContext context = new AppDbContext();

            //var result = context.Employees
            //    .Join(context.Departments,
            //    e => e.DepartmentId,
            //    d => d.Id,
            //    (e, d) => new
            //    {
            //        empId = e.Id,
            //        empName = e.Name,
            //        deptId = d.Id,
            //        deptName = d.Name
            //    });

            //var result =
            //    from e in context.Employees
            //    join d in context.Departments
            //    on e.DepartmentId equals d.Id
            //    select new
            //    {
            //        empId = e.Id,
            //        empName = e.Name,
            //        deptId = d.Id,
            //        deptName = d.Name
            //    };

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region V09 Tracking vs NoTracking
            //using AppDbContext context = new AppDbContext();

            //var result = context.Employees.FirstOrDefault(e => e.Id == 10);

            //Console.WriteLine(context.Entry(result).State); // Unchanged

            //result.Name = "Amr";

            //Console.WriteLine(context.Entry(result).State); // Modified




            //var result = context.Employees.AsNoTracking().FirstOrDefault(e => e.Id == 10);

            //Console.WriteLine(context.Entry(result).State); // Unchanged

            //result.Name = "Amr";

            //Console.WriteLine(context.Entry(result).State); // Modified
            #endregion

            #region V10 Remote vs Local
            //using AppDbContext context = new AppDbContext();

            // Remotly
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();
            //context.Employees.Any();


            // Local
            //context.Employees.Load();

            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            //context.Employees.Local.Any();
            #endregion

            #region V13 Mapping View
            //using AppDbContext context = new AppDbContext();

            //var result = context.DepartmentWorkers.FromSqlRaw("Select * From DepartmentWorkers");

            //foreach(var item in result)
            //{
            //    Console.WriteLine($"EmpName: {item.EmpName}, DeptName: {item.DeptName}");
            //}
            #endregion
        }
    }
}
