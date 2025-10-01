namespace SharedClassLibrary.Identity.Authorization
{
    public class RoleCheckRequest
    {
        public string[]? RequiredRoles { get; set; } = Array.Empty<string>();
        public ClaimRequirement[]? RequiredClaims { get; set; }        
    }
}