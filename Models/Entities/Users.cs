using System.ComponentModel.DataAnnotations; 

namespace LoginApp.Models.Entities;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = null!;

    [Required]
    public string PasswordHash { get; set; } = null!;

    // 1: aktif, 2: yeni üye, 3: suspended, 4: silinmiş
    public int Status { get; set; } = 2; 

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string? RegistrationIp { get; set; }
    public string? RegistrationUserAgentHash { get; set; }
}