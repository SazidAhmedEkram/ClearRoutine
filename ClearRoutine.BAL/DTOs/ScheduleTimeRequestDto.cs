using System.ComponentModel.DataAnnotations;

namespace ClearRoutine.BAL.DTOs;

public class ScheduleTimeRequestDto
{
    [Required]
    public TimeSpan DoseTime { get; set; }

    [MaxLength(50)]
    public string? Label { get; set; }
}