namespace SharedClassLibrary.Identity.Authorization
{
    public class ClaimRequirement
    {
        public string ClaimType { get; set; }
        public string ClaimValue { get; set; }
        public bool IsWildcard { get; set; }
        
        public ClaimRequirement()
        {
        }
        
        public ClaimRequirement(string claimType, string claimValue)
        {
            ClaimType = claimType;
            ClaimValue = claimValue;
            IsWildcard = claimValue == "*"; // wildcard для любого значения
        }
        
        public static ClaimRequirement Parse(string claimString)
        {
            var parts = claimString.Split('=');
            if (parts.Length != 2)
                throw new ArgumentException($"Invalid claim format: {claimString}. Expected 'Type=Value'");
                
            return new ClaimRequirement(parts[0].Trim(), parts[1].Trim());
        }
        
        public bool Matches(string claimType, string claimValue)
        {
            return claimType == ClaimType && 
                (IsWildcard || claimValue == ClaimValue);
        }
    }
}