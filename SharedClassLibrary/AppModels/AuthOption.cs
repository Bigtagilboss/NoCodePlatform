namespace SharedClassLibrary.AppModels;

public class AuthOptions
{
    public string SessionId { get; set; }
    public string ISSUER { get; set; } //Потребитель
    public string AUDIENCE { get; set; } // Издатель
    public string? UserName { get; set; } // логин
    public string? Password { get; set; } // пароль
    public int? Untn { get; set; } // унтн
    public string? Key { get; set; }   // ключ для шифрации
    public string? Token { get; set; }   // ключ для шифрации
    public int LIFETIME { get; set; } = 10; // время жизни токена

    public static AuthOptions GetDefaultParams(){
        return new AuthOptions
        {
            ISSUER = "Identity",
            AUDIENCE = Servers.ThisApplication,
            LIFETIME = 10,
        };
    }
}
