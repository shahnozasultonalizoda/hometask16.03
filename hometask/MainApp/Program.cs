using Domain.Models;
using Infrastructure.Services;

var depServices = new DepartmentService();
var empServices = new EmployeeService();

var dep = new Department()
dep.Name = "kdnsvk";
dep.Description = "dknk jfd";

var dep1 = new Department();
dep1.Name = "sdkcnsj";
dep1.Description = "ldnmvkd";

depServices.AddDepartments(dep);
depServices.AddDepartments(dep1);

var emp = new Employee();
emp.Firstname = "Gdcnd";
emp.LastName = "Lejvbs";
emp.BirthDay = new DateTime(1990, 5, 10);
emp.Salary = 4972;
// emp.Department = dep;

var emp1 = new Employee();
emp.Firstname = "Anna";
emp.LastName = "Brown";
emp.BirthDay = new DateTime(1992, 8, 22);
emp.Salary = 3400;
// emp.Department = dep1;

empServices.AddEmployees(emp);
empServices.AddEmployees(emp1);

foreach (var item in empServices.GetEmployees())
{
    System.Console.WriteLine($"{item.Firstname}-{item.LastName}-{item.BirthDay}-{item.Salary}-{item.Department}");
}

System.Console.WriteLine(empServices.CountEmployees());


foreach(var item in depServices.GetDepartments())
{
    System.Console.WriteLine($"{item.Name} {item.Description}");
}
System.Console.WriteLine(depServices.CountDepartments());


