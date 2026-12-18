using ConsoleApp1;

var listDepartments = new List<string> { "IT" ,"Sales", "Marketing", "IT" ,"Marketing"};
var listEmployees = new List<string> { "Alice", "Bob", "Alba","Jan", "Ana" };
var listSalaries = new List<decimal> { 60000, 10000, 30000, 50000, 30000 };

var result = Departments.SortedDepartments(listDepartments, listEmployees, listSalaries);
Console.WriteLine(string.Join(", ", result));