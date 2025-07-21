using Microsoft.AspNetCore.Identity;

namespace TelaDeLogin.Services.Implementations;

public class PasswordService
{
    private readonly PasswordHasher<object> _hasher = new PasswordHasher<object>();

    public string HashPassword(string password)
    {
        return _hasher.HashPassword(null, password);
    }

    public bool ValidatePassword(string password, string hash)
    {
        var result = _hasher.VerifyHashedPassword(null, hash, password);
        return result == PasswordVerificationResult.Success;
    }
}