using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearRoutine.DAL.Entities;

[Table("Treatment")]
public class Treatment
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Active";

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;
}
