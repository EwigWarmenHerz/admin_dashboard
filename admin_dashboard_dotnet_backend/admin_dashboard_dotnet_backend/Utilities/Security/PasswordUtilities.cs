using Microsoft.AspNetCore.Identity;

namespace admin_dashboard_dotnet_backend.Utilities.Security;

public class PasswordUtilities: IPasswordUtilities {
    private static readonly PasswordHasher<string> PasswordHasher = new PasswordHasher<string>();
    public string HashPassword(string password) {
        return PasswordHasher.HashPassword(null, password);
    }

    public bool VerifyHashedPassword(string hashedPassword, string providedPassword) {
        var result = PasswordHasher.VerifyHashedPassword(null, hashedPassword, providedPassword);
        return result == PasswordVerificationResult.Success;
    }
}