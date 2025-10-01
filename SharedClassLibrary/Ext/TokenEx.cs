using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using SharedClassLibrary.AppModels;
using SharedClassLibrary.Identity;

namespace SharedClassLibrary.Extentions
{
    public static class TokenEx
    {
        /// <summary>
        /// Метод синхронизации вермени в сервисе авторизации и локальном приложении 
        /// </summary>
        /// <param name="notBefore"></param>
        /// <param name="expires"></param>
        /// <param name="tokenToValidate"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public static bool CustomLifetimeValidator(DateTime? notBefore, DateTime? expires, SecurityToken tokenToValidate, TokenValidationParameters @param)
        {
            if (expires != null)
            {
                return expires >= DateTime.UtcNow.AddHours(5); //Гринвич + наш часовой пояс. Нужно только для сопоставления времени генерации токена и его проверки. Ни на что не влияет и никуда не записывается
            }
            return false;
        }

        /// <summary>
        /// Метод проверки токена валидации
        /// </summary>
        /// <param name="accessToken"></param>
        /// <returns></returns>
        public static bool ValidateToken(string? accessToken)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();

                    if (tokenHandler.CanReadToken(accessToken))
                    {
                        TokenValidationParameters tokenValidationParameters = GetTokenValidationParameters();
                        var handler = new JwtSecurityTokenHandler();

                        tokenHandler.ValidateToken(accessToken, tokenValidationParameters, out SecurityToken validatedToken);

                        if (validatedToken is JwtSecurityToken jwtSecurityToken)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        

        /// <summary>
        /// Метод проверки и обновления рефреш токена
        /// </summary>
        /// <param name="refreshToken">Токен обновления</param>
        /// <returns></returns>
        public static async Task<TokenResponse> RefreshToken(TokenResponse tokenResponse)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(tokenResponse.AccessToken))
                {
                    using var identity = new HttpClient();
                    identity.BaseAddress = new Uri(Servers.IdentityUrl);
                    identity.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenResponse.AccessToken);
                    identity.DefaultRequestHeaders.Add("Application", Servers.ThisApplication);
                        

                    var authOptions = AuthOptions.GetDefaultParams();

                    var response = await identity.PostAsync(requestUri: $"api/Account/refresh", content: new FormUrlEncodedContent(
                            new Dictionary<string, string>
                            {
                                { "ISSUER", authOptions.ISSUER },
                                { "AUDIENCE", authOptions.AUDIENCE },
                                { "LIFETIME", authOptions.LIFETIME.ToString() }
                            }
                        )
                    );

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var obj = JsonConvert.DeserializeObject<TokenResponse>(json);
                        return obj;
                    }
                    else
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        throw new Exception(error);
                    }
                }
                else
                {
                    throw new Exception("Пустой токен");
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Метод получения токена по данным авторизации
        /// </summary>
        /// <param name="user">Данные пользователя</param>
        /// <returns></returns>
        public static async Task<TokenResponse> LoginUser(User user)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(user.UserName) && !string.IsNullOrWhiteSpace(user.Password))
                {

                    using var identity = new HttpClient();
                    identity.BaseAddress = new Uri(Servers.IdentityUrl);
                    identity.DefaultRequestHeaders.Add("Application", Servers.ThisApplication);

                    var authOptions = AuthOptions.GetDefaultParams();
                    var response = await identity.PostAsync($"api/Account/login", new FormUrlEncodedContent(
                            new Dictionary<string, string> {
                                {
                                    "param", JsonConvert.SerializeObject(
                                        new {
                                            UserName = user.UserName ,
                                            Password = user.Password ,
                                            ISSUER = authOptions.ISSUER,
                                            AUDIENCE = authOptions.AUDIENCE,
                                            LIFETIME = authOptions.LIFETIME
                                        }
                                ) },
                            }
                        )
                    );

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var obj = JsonConvert.DeserializeObject<TokenResponse>(json);
                        return obj;
                    }
                    else
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            throw new UserNotFoundException(error);
                        }
                        else
                        {
                            throw new UserNonAuthorizeException(error);
                        }
                    }
                }
                else
                {
                    throw new UserEmptyDataException("Пустой логин или пароль");
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Метод проверки наличия пользователя и выдачи токена (Для внешних систем oracle) 
        /// </summary>
        /// <param name="user">Данные пользователя</param>
        /// <returns></returns>
        public static async Task<TokenResponse> CheckUser(User user)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(user.UserName))
                {
                    using var identity = new HttpClient();
                    identity.BaseAddress = new Uri(Servers.IdentityUrl);
                    identity.DefaultRequestHeaders.Add("Application", Servers.ThisApplication);

                    var authOptions = AuthOptions.GetDefaultParams();
                    var response = await identity.PostAsync($"api/Account/checkUser", new FormUrlEncodedContent(
                    // var response = await identity.PostAsync($"/login", new FormUrlEncodedContent(
                            new Dictionary<string, string> {
                                { "param", JsonConvert.SerializeObject(
                                    new {
                                        UserName = user.UserName ,
                                        ISSUER = authOptions.ISSUER,
                                        AUDIENCE = authOptions.AUDIENCE,
                                        LIFETIME = authOptions.LIFETIME
                                    }
                                ) },
                            }
                        )
                    );

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var obj = JsonConvert.DeserializeObject<TokenResponse>(json);
                        if (obj == null)
                        {
                            throw new Exception("Невозможно преобразовать объект из json");
                        }
                        return obj;
                    }
                    else
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            throw new UserNotFoundException(error);
                        }
                        else
                        {
                            throw new UserNonAuthorizeException(error);
                        }
                    }
                }
                else
                {
                    throw new UserEmptyDataException("Пустой логин");
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Метод проверки наличия пользователя (Для внешних систем oracle) 
        /// </summary>
        /// <param name="user">Данные пользователя</param>
        /// <returns></returns>
        public static async Task<User?> Register(User user)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(user.UserName) && !string.IsNullOrWhiteSpace(user.Password))
                {
                    using var identity = new HttpClient();
                    identity.BaseAddress = new Uri(Servers.IdentityUrl);
                    identity.DefaultRequestHeaders.Add("Application", Servers.ThisApplication);

                    var response = await identity.PostAsync($"api/Account/checkUser", new FormUrlEncodedContent(
                            new Dictionary<string, string>
                            {
                                { "param", JsonConvert.SerializeObject(user) },
                            }
                        )
                    );

                    if (response.IsSuccessStatusCode)
                    {
                        return user;
                    }
                    else
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            throw new UserNotFoundException(error);
                        }
                        else
                        {
                            throw new UserNonAuthorizeException(error);
                        }
                    }
                }
                else
                {
                    throw new UserEmptyDataException("Пустой логин");
                }
            }
            catch
            {
                throw;
            }
        }

        public static User ReadToken(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                if (!handler.CanReadToken(token))
                {
                    throw new Exception("Невозможно прочитать токен");
                }

                var jwtSecurityToken = handler.ReadToken(token) as JwtSecurityToken;

                var claimsToken = jwtSecurityToken.Claims.ToList();
                var userId = claimsToken.SingleOrDefault(p => p.Type == "UserId"); // У корректного токена должен быть UserId, так как иначе невозможно работать дальше

                if (userId?.Value == null)
                {
                    throw new Exception("У пользователя нет привязки к IDM. Нет доступа к системам.");
                }

                var userData = new User
                {
                    IdmPersonId = userId.Value
                };

                return userData;
            }
            catch
            {
                throw;
            }
        }

        public static async Task<string> GetUserData(string userName)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(userName))
                {
                    using var identity = new HttpClient();
                    identity.BaseAddress = new Uri(Servers.IdentityUrl);
                    identity.DefaultRequestHeaders.Add("Application", Servers.ThisApplication);

                    var response = await identity.PostAsync($"api/Account/getUserData", new FormUrlEncodedContent(
                            new Dictionary<string, string>
                            {
                                { "userName", userName },
                            }
                        )
                    );

                    if (response.IsSuccessStatusCode)
                    {
                        return await response.Content.ReadAsStringAsync();
                    }
                    else
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        throw new Exception(error);
                    }
                }
                else
                {
                    throw new Exception("Пустое имя пользователя");
                }
            }
            catch
            {
                throw;
            }
        }
    
        public static async Task<bool> CheckRoles(TokenResponse tokenResponse, string Roles)
        {
            try
            {
                using var identity = new HttpClient();
                identity.BaseAddress = new Uri(Servers.IdentityUrl);
                identity.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenResponse.AccessToken);
                identity.DefaultRequestHeaders.Add("Application", Servers.ThisApplication);

                var response = await identity.PostAsync("api/Account/checkRoles", new FormUrlEncodedContent(new Dictionary<string, string> { { "param", Roles } }));
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception(error);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        class PublicKeyResponse
        {
            public required string PublicKey { get; set; }
        }
        
        public static async Task<string> GetPublicKey()
        {
            try
            {
                using var identity = new HttpClient();
                identity.BaseAddress = new Uri(Servers.IdentityUrl);
                identity.DefaultRequestHeaders.Add("Application", Servers.ThisApplication);

                var response = await identity.GetFromJsonAsync<PublicKeyResponse>("api/Account/public-key");

                return response.PublicKey;
            }
            catch
            {
                throw;
            }
        }
        
        /// <summary>
        /// Получение стандартного объекта валидационных параметров для проверок токена. Перенос в js из-за ограничений WASM
        /// </summary>
        /// <returns></returns>
        public static TokenValidationParameters GetTokenValidationParameters()
        {
            var publicKey = Task.Run(GetPublicKey);

            publicKey.Wait();

            var rsa = RSA.Create();
            rsa.ImportFromPem(publicKey.Result);

            return new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = false, //отключено для проверок
                LifetimeValidator = CustomLifetimeValidator,
                ValidateIssuerSigningKey = true, // or true ???
                IssuerSigningKey = new RsaSecurityKey(rsa)
            };
        }
    }
}