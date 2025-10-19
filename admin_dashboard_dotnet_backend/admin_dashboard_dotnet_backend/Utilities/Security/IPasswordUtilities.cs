namespace admin_dashboard_dotnet_backend.Utilities.Security;

public interface IPasswordUtilities {
    string HashPassword(string password);
    bool VerifyHashedPassword(string hashedPassword, string providedPassword);
}