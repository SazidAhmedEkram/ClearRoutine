using System.ComponentModel.DataAnnotations;

namespace ClearRoutine.BAL.DTOs;

public class MedicineRequestDto
{
    [Required(ErrorMessage = "Medicine name is required.")]
    [StringLength(200)]
    public string MedicineName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Medicine type is required.")]
    [StringLength(50)]
    public string MedicineType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Strength is required.")]
    [StringLength(100)]
    public string Strength { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [StringLength(2000)]
    public string? Instructions { get; set; }
}
