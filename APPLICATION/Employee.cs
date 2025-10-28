using APPLICATION.Abstractions;

namespace APPLICATION;

public class Employee : IEntityMarker
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
}
