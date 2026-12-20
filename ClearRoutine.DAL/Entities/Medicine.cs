using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearRoutine.DAL.Entities;

[Table("Medicine")]
public class Medicine
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [StringLength(200)]
    public string MedicineName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string MedicineType { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Strength { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [StringLength(2000)]
    public string? Instructions { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Guid UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;
    
    public ICollection<MedicineSchedule> MedicineSchedules { get; set; }
        = new List<MedicineSchedule>();
}
