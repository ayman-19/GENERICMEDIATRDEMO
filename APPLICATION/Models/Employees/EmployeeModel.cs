using APPLICATION.Abstractions;

namespace APPLICATION.Models.Employees;

public class EmployeeModel : IModelMarker
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
}
