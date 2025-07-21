using System.ComponentModel.DataAnnotations;

namespace TelaDeLogin.ViewModels;

public class UserCreateViewModel
{
    [Required, EmailAddress]
    public string Email { get; init; }
    [Required, 
     MinLength(8, ErrorMessage = "Field {0} should be at least 8 characters.")]
    public string Password { get; init; }
    [Required, 
     Compare("Password", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; init; }
}