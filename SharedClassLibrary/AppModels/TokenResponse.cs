namespace SharedClassLibrary.AppModels;

public class TokenResponse
{
    public string? AccessToken { get; set; }
    public string? TimeEnd { get; set; }

    public TokenResponse(string _AccessToken)
    {
        AccessToken = _AccessToken;
    }
}
