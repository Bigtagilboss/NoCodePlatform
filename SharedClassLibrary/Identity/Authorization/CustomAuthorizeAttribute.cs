using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SharedClassLibrary.Extentions;
using SharedClassLibrary.AppModels;
using System.Text.Json;

namespace SharedClassLibrary.Identity.Authorization;

public class CustomAuthorizeAttribute : ActionFilterAttribute
{
    private readonly string? Roles;
    private readonly ClaimRequirement[]? Claims;

    // Конструктор только для ролей
    public CustomAuthorizeAttribute(string? roles = null)
    {
        Roles = roles;
        Claims = null;
    }

    // Конструктор для ролей + claims
    public CustomAuthorizeAttribute(string roles, params string[] claims)
    {
        Roles = roles;
        Claims = claims.Select(ClaimRequirement.Parse).ToArray();
    }

    public override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        try
        {
            Execute(filterContext).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            filterContext.Result = new ObjectResult(ex.Message) { StatusCode = 500 };
            base.OnActionExecuting(filterContext);
        }
    }

    private async Task Execute(ActionExecutingContext filterContext)
    {
        var context = filterContext.HttpContext;
        try
        {
            var authorizationHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (authorizationHeader == null || !authorizationHeader.StartsWith("Bearer "))
            {
                throw new UserNonAuthorizeException("Нет валидного токена");
            }

            var token = authorizationHeader.Substring("Bearer ".Length);

            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(token))
            {
                throw new UserNonAuthorizeException("Невозможно прочитать токен");
            }

            var tokenResponse = new TokenResponse(token);

            // Формируем строку для проверки ролей и claims
            var rolesCheckString = BuildRolesCheckString();

            if (TokenEx.ValidateToken(tokenResponse.AccessToken))
            {
                if (!string.IsNullOrEmpty(rolesCheckString))
                {
                    try
                    {
                        await TokenEx.CheckRoles(tokenResponse, rolesCheckString).ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        throw new UserPermissionException(ex.Message);
                    }
                }
            }
            else
            {
                try
                {
                    tokenResponse = await TokenEx.RefreshToken(tokenResponse).ConfigureAwait(false);

                    if (!string.IsNullOrEmpty(rolesCheckString))
                    {
                        await TokenEx.CheckRoles(tokenResponse, rolesCheckString).ConfigureAwait(false);
                    }
                }
                catch (Exception ex)
                {
                    throw new UserPermissionException(ex.Message);
                }
            }
            base.OnActionExecuting(filterContext);
        }
        catch (UserNonAuthorizeException ex401)
        {
            filterContext.Result = new UnauthorizedObjectResult(ex401.Message) { StatusCode = 401 };
            base.OnActionExecuting(filterContext);
        }
        catch (UserPermissionException ex403)
        {
            filterContext.Result = new UnauthorizedObjectResult(ex403.Message) { StatusCode = 403 };
            base.OnActionExecuting(filterContext);
        }
        catch (Exception ex500)
        {
            filterContext.Result = new ObjectResult(ex500.Message) { StatusCode = 500 };
            base.OnActionExecuting(filterContext);
        }
    }

    private string BuildRolesCheckString()
    {
        if (string.IsNullOrEmpty(Roles) && (Claims == null || Claims.Length == 0))
        {
            return null;
        }

        var request = new
        {
            RequiredRoles = Roles?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                .Select(r => r.Trim())
                                                .ToArray() ?? Array.Empty<string>(),
            RequiredClaims = Claims?.Select(c => new { c.ClaimType, c.ClaimValue, c.IsWildcard })
                                                .ToArray() ?? Array.Empty<object>()
        };

        return JsonSerializer.Serialize(request);
    }
}