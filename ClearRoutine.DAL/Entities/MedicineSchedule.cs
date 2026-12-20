using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearRoutine.DAL.Entities;

[Table("MedicineSchedules")]
public class MedicineSchedule
{
    [Key]
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid MedicineId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("MedicineId")]
    public Medicine Medicine { get; set; } = null!;

    public ICollection<ScheduleTime> ScheduleTimes { get; set; }
        = new List<ScheduleTime>();
}