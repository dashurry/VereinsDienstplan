namespace Domain.Entities;

public class Period
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public ICollection<Shift> Shifts { get; set; } = [];
}
