using ApathyLink.Modules.Users.Contracts;
using ApathyLink.Modules.Users.DTO;
using System.Security.Claims;

namespace ApathyLink.Middleware
{
    /// <summary>
    /// JIT provisioning implementation
    /// </summary>
    public class UserProvisioningMiddleware
    {
        private readonly RequestDelegate _next;

        public UserProvisioningMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext, IUserService userService)
        {
            if (httpContext.User.Identity?.IsAuthenticated == true)
            {
                ClaimsPrincipal claims = httpContext.User;

                bool guid = Guid.TryParse(claims.FindFirstValue("sub"), out Guid keycloakId);
                string login = claims.FindFirstValue("preferred_username") ?? string.Empty;

                if (!guid ||
                    string.IsNullOrEmpty(login))
                {
                    httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }

                if (await userService.IsKeycloakIdRegistered(keycloakId) == false)
                {
                    await userService.Create(new UserCreateDTO()
                    {
                        KeycloakId = keycloakId,
                        Login = login
                    });
                }
            }
            await _next(httpContext);
        }
    }
}
