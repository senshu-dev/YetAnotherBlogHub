using System.ComponentModel.DataAnnotations;

namespace BlogHub.Identity.Models;

public sealed record RegisterViewModel
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
