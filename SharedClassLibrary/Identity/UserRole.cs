namespace SharedClassLibrary.Identity;
public class UserRole
{
    public string RoleName { get; set; } // Например, "Prostoi"
    public string[]? Extensions { get; set; } // Например, ["Department\\32", "Department\\21"]
    public UserRole(string Role, string[]? Ext = null)
    {
        RoleName = Role;
        Extensions = Ext;
    }
}
