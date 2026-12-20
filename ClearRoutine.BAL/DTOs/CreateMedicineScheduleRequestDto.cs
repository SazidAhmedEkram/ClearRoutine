using System.ComponentModel.DataAnnotations;

namespace ClearRoutine.BAL.DTOs;

public class CreateMedicineScheduleRequestDto
{
    [Required]
    public Guid MedicineId { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    [Required]
    public List<ScheduleTimeRequestDto> ScheduleTimes { get; set; }
        = new List<ScheduleTimeRequestDto>();
}