using System.ComponentModel.DataAnnotations;

namespace ClearRoutine.BAL.DTOs;

public class UpdateMedicineScheduleRequestDto
{
    [Required]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool IsActive { get; set; }

    [Required]
    public List<ScheduleTimeRequestDto> ScheduleTimes { get; set; }
        = new List<ScheduleTimeRequestDto>();
}