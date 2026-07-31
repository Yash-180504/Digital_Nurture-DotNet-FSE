using EmployeeApi.Models;

namespace EmployeeApi.Services;

public class EmployeeService
{
    private readonly List<Employee> _employees =
    [
        new Employee
        {
            Id = 1,
            Name = "Bhargav",
            Department = "Engineering",
            Salary = 60000
        },
        new Employee
        {
            Id = 2,
            Name = "Alice",
            Department = "HR",
            Salary = 45000
        }
    ];

    public List<Employee> GetAll()
    {
        return _employees;
    }

    public Employee? GetById(int id)
    {
        return _employees.FirstOrDefault(e => e.Id == id);
    }

    public void Add(Employee employee)
    {
        _employees.Add(employee);
    }
}