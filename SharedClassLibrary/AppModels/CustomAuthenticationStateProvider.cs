using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using Blazored.LocalStorage;
using SharedClassLibrary.Extentions;
using Microsoft.JSInterop;
using SharedClassLibrary.AppModels;

public class CustomAuthenticationStateProvider(ILocalStorageService localStorage, IJSRuntime jsRuntime) : AuthenticationStateProvider
{
    private const string lsKey = $"{Servers.IndentityService}.userData";


    public ILocalStorageService _localStorage { get; set; } = localStorage;
    public IJSRuntime _jsRuntime { get; set; } = jsRuntime;

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        ClaimsPrincipal user = new ClaimsPrincipal(new ClaimsIdentity());
        try
        {
            var token = await GetLocalStoragesData(); // получение данных из браузерного хранилища

            if (token != null)
            {
                if (TokenEx.ValidateToken(token.AccessToken))
                {
                    // var check = await TokenEx.CheckRoles(token, @"[{""RoleName"":""Admin"" }]");
                    user = GetUserClaims(token);

                    await SaveLocalStoragesData(token);
                    return new AuthenticationState(user); // Возвращаем состояние авторизации                        
                }
                else
                {
                    // var check = await TokenEx.CheckRoles(token, @"[{""RoleName"":""Admin"" }]");
                    user = GetUserClaims(token);

                    token = await TokenEx.RefreshToken(token);


                    await SaveLocalStoragesData(token);
                    return new AuthenticationState(user); // Возвращаем состояние авторизации                        
                }
            }

        }
        catch
        {
            await ClearData();
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        return new AuthenticationState(user);
    }

    private ClaimsPrincipal GetUserClaims(TokenResponse token)
    {
        try
        {
            var userData = TokenEx.ReadToken(token.AccessToken);

            // Создаем идентичность с необходимыми утверждениями
            var claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.Name, userData.IdmPersonId),
                    new Claim(ClaimTypes.AuthenticationMethod, "CustomAuth")
                };

            var identity = new ClaimsIdentity(claims, "Cookies"); // Тип аутентификации
            return new ClaimsPrincipal(identity); // Устанавливаем нового пользователя
        }
        catch
        {
            throw;
        }
    }



    public async Task<AuthenticationState> ClearData()
    {
        ClaimsPrincipal user = new ClaimsPrincipal(new ClaimsIdentity());

        try
        {
            await _localStorage.RemoveItemAsync(lsKey);
        }
        catch { }

        return new AuthenticationState(user);
    }


    public async Task SaveLocalStoragesData(TokenResponse token)
    {
        try
        {
            await _localStorage.SetItemAsync(lsKey, token.AccessToken);
        }
        catch { }
    }

    public async Task<TokenResponse> GetLocalStoragesData()
    {
        try
        {
            string? userToken = "";

            try
            {
                userToken = await _localStorage.GetItemAsync<string>(lsKey);
            }
            catch { }


            if (!string.IsNullOrWhiteSpace(userToken))
            {
                return new TokenResponse(userToken);
            }
            else
            {
                throw new Exception("Невозможно получить токен");
            }
        }
        catch
        {
            throw;
        }
    }

    public async Task<bool> JSValidateTokenAsync(string token)
    {
        try
        {
            var pem = await TokenEx.GetPublicKey();

            await _jsRuntime.InvokeVoidAsync("authInterop.importPublicKey", pem);
            return await _jsRuntime.InvokeAsync<bool>("authInterop.verifyToken", token);
        }
        catch
        {
            return false;
        }
    }

    // Метод для обновления состояния аутентификации
    public void ClearUser()
    {
        NotifyAuthenticationStateChanged(ClearData());
    }        

}