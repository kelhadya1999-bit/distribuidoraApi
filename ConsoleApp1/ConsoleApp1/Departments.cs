namespace ConsoleApp1;

public static class Departments
{
    public static List<string> SortedDepartments(
        List<string> departments,
        List<string> employees,
        List<decimal> salaries)
    {
        if (departments.Count != employees.Count || employees.Count != salaries.Count)
            throw new ArgumentException("Las tres listas deben tener el mismo tamaño.");

        return departments
            .Select((dept, i) => (Department: dept, Employee: employees[i], Salary: salaries[i]))
            .GroupBy(x => x.Department)
            .Select(g => new
            {
                Name = g.Key,
                Average = g.Average(x => x.Salary),
                Count = g.Count(),
                Members = g.OrderByDescending(x => x.Salary)
                          .ThenBy(x => x.Employee, StringComparer.Ordinal)
                          .ToList()
            })
            .OrderByDescending(d => d.Average)
            .ThenByDescending(d => d.Count)
            .ThenBy(d => d.Name, StringComparer.Ordinal)
            .Select(d => $"{d.Name}: {string.Join(", ", d.Members.Select(m => $"{m.Employee} {m.Salary}"))}")
            .ToList();
    }
}