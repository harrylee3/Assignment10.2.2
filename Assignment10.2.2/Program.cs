// Write a program to create a list of employees. Consider a
// hard coded list. Display all employees who have salary more
// than $5000 and age < 30

List<Employee> employeeList = new List<Employee>()
{
    new Employee() { Id = 1, Name = "John", Age = 31, Salary = 6000 },
    new Employee() { Id = 2, Name = "Jane", Age = 32, Salary = 4500 },
    new Employee() { Id = 3, Name = "Sam", Age = 25, Salary = 7000 },
    new Employee() { Id = 4, Name = "Sara", Age = 29, Salary = 4800 },
    new Employee() { Id = 5, Name = "Mike", Age = 35, Salary = 5200 },
    new Employee() { Id = 6, Name = "Emma", Age = 27, Salary = 8000 }
};

var employeeResult = from employee in employeeList
             where employee.Salary > 5000 && employee.Age > 30
             select new { employee.Id, employee.Name, employee.Age, employee.Salary };

Console.WriteLine("Employees with salary more than $5000 and age < 30:");
foreach (var employee in employeeResult)
{
    Console.WriteLine($"Id: {employee.Id}, Name: {employee.Name}, Age: {employee.Age}, Salary: {employee.Salary}");
}
class Employee
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int Age { get; set; }
    public double Salary { get; set; }
}

