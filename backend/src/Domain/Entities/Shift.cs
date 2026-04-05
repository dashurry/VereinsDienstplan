namespace Domain.Entities;

public class Shift
{
    public Guid Id { get; set; }
    public Guid PeriodId { get; set; }
    public Guid RoleId { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
    public int MaxAssignees { get; set; } = 1;

    public Period Period { get; set; } = null!;
    public Role Role { get; set; } = null!;
    public ICollection<Assignment> Assignments { get; set; } = [];
}
