using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ClearRoutine.DAL.Entities;


[Table("ApplicationUser")]
[Index(nameof(Email), IsUnique = true)]
public class ApplicationUser
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required(ErrorMessage = "Provide your Full name")]
    [StringLength(100)]
    [Column(TypeName = "longtext")]
    public string FullName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Provide your Email")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    [StringLength(255)]
    public string Email { get; set; }  = string.Empty;
    
    
    [Required(ErrorMessage = "Provide your Password")]
    [MinLength(8, ErrorMessage = "Minimum character length is 8")]
    public string PasswordHash { get; set; } = string.Empty;
    
    public string? ProfilePictureUrl { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
