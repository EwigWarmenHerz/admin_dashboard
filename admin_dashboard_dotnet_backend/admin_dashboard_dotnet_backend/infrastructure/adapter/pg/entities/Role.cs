namespace admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    public ICollection<User> Users { get; set; } = new List<User>();
    
}