using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearRoutine.DAL.Entities;

[Table("ScheduleTimes")]
public class ScheduleTime
{
    [Key]
    public Guid Id { get; set; }

    public Guid ScheduleId { get; set; }

    public TimeSpan DoseTime { get; set; }

    [MaxLength(50)]
    public string? Label { get; set; }

    [ForeignKey("ScheduleId")]
    public MedicineSchedule MedicineSchedule { get; set; } = null!;
}