using System.ComponentModel.DataAnnotations;

namespace CosmeticShop.Models;

public enum UserRole
{
    Admin,
    Client
}

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Login { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Client;

    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;
}
