using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.config;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;
using Microsoft.EntityFrameworkCore;

namespace admin_dashboard_dotnet_backend.infrastructure.adapter.pg.users;

public class UserRepository(StoreContext storeContext, ILogger<UserRepository> logger): IUserRepository {
    public async Task<User?> GetUserByEmailAsync(string email) {
        return  await storeContext.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> SaveUser(User user) {
        try {
            await storeContext.Users.AddAsync(user);
            await storeContext.SaveChangesAsync();
            logger.LogInformation("User with email {Email} saved successfully", user.Email);
            return true;

        }
        catch (Exception e) {
            logger.LogError(e, "Error saving user with email {Email} in the database", user.Email);
            return false;
        }
    }

    public async Task<bool> UpdateUser(User user) { 
        try {
            storeContext.Users.Update(user);
            await storeContext.SaveChangesAsync();
            logger.LogInformation("User with email {Email} updated", user.Email);
            return true;
        }
        catch (Exception e) {
            logger.LogError(e, "Error updating user with email {Email} in the database", user.Email);
            return false;
        }
    }

    public async Task<bool> DeleteUser(string userEmail) {
        try {
            var user = await GetUserByEmailAsync(userEmail);
            if (user == null) {
                logger.LogWarning("User {Email} not found", userEmail);
                return false;
            }
            storeContext.Users.Remove(user);
            await storeContext.SaveChangesAsync();
            logger.LogInformation("User with email {Email} deleted", userEmail);
            return true;
        }
        catch (Exception e) {
            logger.LogError(e, "Error deleting the user with email {Email}", userEmail);
            return false;
        }
    }
}