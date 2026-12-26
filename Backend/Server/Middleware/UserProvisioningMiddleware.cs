using ApathyLink.Modules.Users.Contracts;
using Microsoft.AspNetCore.Authorization;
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

                bool guid = Guid.TryParse(claims.FindFirstValue("sub"), out Guid userId);
                string login = claims.FindFirstValue("preferred_username") ?? string.Empty;

                if (!guid ||
                    string.IsNullOrEmpty(login))
                {
                    httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }

                if (await userService.GetById(userId) == null)
                {
                    await userService.Create(new Modules.Users.DTO.UserCreateDTO()
                    {
                        Id = userId,
                        Login = login
                    });
                }
            }
            await _next(httpContext);
        }
    }
}
