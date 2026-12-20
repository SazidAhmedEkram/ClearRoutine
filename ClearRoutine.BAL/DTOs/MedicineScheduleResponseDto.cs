namespace ClearRoutine.BAL.DTOs;

public class MedicineScheduleResponseDto
{
    public Guid Id { get; set; }

    public Guid MedicineId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<ScheduleTimeRequestDto> ScheduleTimes { get; set; }
        = new List<ScheduleTimeRequestDto>();
}