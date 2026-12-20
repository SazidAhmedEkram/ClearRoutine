namespace ClearRoutine.BAL.DTOs;

public class MedicineResponseDto
{
    public Guid Id { get; set; }

    public string MedicineName { get; set; } = string.Empty;

    public string MedicineType { get; set; } = string.Empty;

    public string Strength { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Instructions { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid UserId { get; set; }
}
