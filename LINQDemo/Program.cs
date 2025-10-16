using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQDemo
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
    }

    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }

    class Program
    {
        static void Main()
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "John", Department = "IT", Salary = 60000, DepartmentId = 1 },
                new Employee { Id = 2, Name = "Sarah", Department = "HR", Salary = 50000, DepartmentId = 2 },
                new Employee { Id = 3, Name = "Steve", Department = "IT", Salary = 70000, DepartmentId = 1 },
                new Employee { Id = 4, Name = "Anna", Department = "Finance", Salary = 80000, DepartmentId = 3 },
                new Employee { Id = 5, Name = "Mike", Department = "Finance", Salary = 65000, DepartmentId = 3 },
                new Employee { Id = 6, Name = "John", Department = "IT", Salary = 60000, DepartmentId = 1 } 
            };

            List<Department> departments = new List<Department>
            {
                new Department { DepartmentId = 1, DepartmentName = "IT" },
                new Department { DepartmentId = 2, DepartmentName = "HR" },
                new Department { DepartmentId = 3, DepartmentName = "Finance" }
            };

            Console.WriteLine("Hands-on LINQ Tasks\n");

            // 1. Filtering Data (Where)
            Console.WriteLine("1) Filtering - employees with salary > 60000:");
            var filtered = employees.Where(e => e.Salary > 60000);
            foreach (var e in filtered)
                Console.WriteLine($"   {e.Name} ({e.Department}) - {e.Salary}");
            Console.WriteLine();

            // 2. Projection (Select) 
            Console.WriteLine("2) Projection - only employee names and salaries:");
            var projection = employees.Select(e => new { e.Name, e.Salary });
            foreach (var p in projection)
                Console.WriteLine($"   {p.Name} - {p.Salary}");
            Console.WriteLine();

            // 3A. Sorting by Name ascending
            Console.WriteLine("3A) Sorting - by Name ascending:");
            var sortByName = employees.OrderBy(e => e.Name);
            foreach (var e in sortByName)
                Console.WriteLine($"   {e.Name} - {e.Department} - {e.Salary}");
            Console.WriteLine();

            // 3B. Sorting by Salary descending
            Console.WriteLine("3B) Sorting - by Salary descending:");
            var sortBySalaryDesc = employees.OrderByDescending(e => e.Salary);
            foreach (var e in sortBySalaryDesc)
                Console.WriteLine($"   {e.Name} - {e.Salary}");
            Console.WriteLine();

            // 4. Grouping (GroupBy) by Department
            Console.WriteLine("4) Grouping - employees grouped by Department:");
            var grouped = employees.GroupBy(e => e.Department);
            foreach (var group in grouped)
            {
                Console.WriteLine($"   Department: {group.Key}");
                foreach (var e in group)
                    Console.WriteLine($"      {e.Name}");
            }
            Console.WriteLine();

            // 5A. Joining Collections (Inner Join)
            Console.WriteLine("5A) Inner Join - EmployeeName + DepartmentName:");
            var innerJoin = from e in employees
                            join d in departments on e.DepartmentId equals d.DepartmentId
                            select new { e.Name, d.DepartmentName };
            foreach (var item in innerJoin)
                Console.WriteLine($"   {item.Name} - {item.DepartmentName}");
            Console.WriteLine();

            // 5B. GroupJoin (left join style)
            Console.WriteLine("5B) GroupJoin - Departments with their employees (including empty departments):");
            var groupJoin = from d in departments
                            join e in employees on d.DepartmentId equals e.DepartmentId into empGroup
                            select new { Department = d.DepartmentName, Employees = empGroup };

            foreach (var dept in groupJoin)
            {
                Console.WriteLine($"   Department: {dept.Department}");
                foreach (var e in dept.Employees)
                    Console.WriteLine($"      {e.Name}");
                if (!dept.Employees.Any())
                    Console.WriteLine("      (no employees)");
            }
            Console.WriteLine();

            // 6. Distinct Elements (Distinct)
            Console.WriteLine("6) Distinct - distinct employee names:");
            var distinctNames = employees.Select(e => e.Name).Distinct();
            foreach (var name in distinctNames)
                Console.WriteLine($"   {name}");
            Console.WriteLine();

            // 7. Pagination (Skip, Take)
            Console.WriteLine("7) Pagination - page 2 (page size = 2):");
            int pageSize = 2;
            int pageNumber = 2; 
            var page2 = employees.Skip((pageNumber - 1) * pageSize).Take(pageSize);
            foreach (var e in page2)
                Console.WriteLine($"   {e.Name} - {e.Department} - {e.Salary}");
            Console.WriteLine();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
