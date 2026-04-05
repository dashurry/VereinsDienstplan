namespace Domain.Entities;

public class Assignment
{
    public Guid Id { get; set; }
    public Guid ShiftId { get; set; }
    public Guid MemberId { get; set; }
    public DateTime AssignedAtUtc { get; set; } = DateTime.UtcNow;

    public Shift Shift { get; set; } = null!;
    public Member Member { get; set; } = null!;
}
