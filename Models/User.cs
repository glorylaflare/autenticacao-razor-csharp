using System.ComponentModel.DataAnnotations;

namespace TelaDeLogin.Models;

public class User
{
    [Key]
    public int Id { get; set; }
    [MaxLength(50, ErrorMessage = "Field {0} has to much characters.")]
    public string? FirstName { get; set; }
    [MaxLength(100, ErrorMessage = "Field {0} has to much characters.")]
    public string? LastName { get; set; }
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "{0} is invalid.")]
    [MaxLength(50, ErrorMessage = "Field {0} has to much characters.")]
    public string Email { get; set; }
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@#$%&*_]).{8,}$", 
        ErrorMessage = "The password must contain at least 1 uppercase letter, 1 lowercase letter, 1 number, 1 special character (@#$%&*_), and at least 8 characters.")]
    public string Password { get; set; }
    public GenderEnum Gender { get; set; }
    [MaxLength(400, ErrorMessage = "Field {0} has to many characters.")]
    public string? About { get; set; }
    public DateOnly BirthDate { get; set; }
    [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "Field {0} number is invalid.")]
    [MaxLength(15, ErrorMessage = "Field {0} has to much characters.")]
    public string? Mobile { get; set; }
    public string? Photo { get; set; }
    [RegularExpression(@"^(https?:\/\/)?(www\.)?linkedin\.com\/.*$", ErrorMessage = "Field {0} must be a valid LinkedIn URL.")]
    [MaxLength(50, ErrorMessage = "Field {0} has to much characters.")]
    public string? LinkedIn { get; set; }
    
    [MaxLength(100, ErrorMessage = "Field {0} has to much characters.")]
    public string? Address { get; set; }
    [MaxLength(50, ErrorMessage = "Field {0} has to much characters.")]
    public string? City { get; set; }
    [MaxLength(50, ErrorMessage = "Field {0} has to much characters.")]
    public string? State { get; set; }
    [MaxLength(50, ErrorMessage = "Field {0} has to much characters.")]
    public string? Country { get; set; }
    /*
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    public DateTime DeletedAt { get; set; }
    */
}

public enum GenderEnum
{
    Male,
    Female
}