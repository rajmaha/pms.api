using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace PMS.API.Common
{
    /// <summary>
    /// Custom AuthorizationMiddlewareResultHandler to drop authorization 
    /// if login token already removed from cache (logged out token).
    /// </summary>
    public class TokenValidationAuthorizationMiddlewareHandler : IAuthorizationMiddlewareResultHandler
    {
        private readonly AuthorizationMiddlewareResultHandler
        DefaultHandler = new AuthorizationMiddlewareResultHandler();
        public async Task HandleAsync(RequestDelegate next,
                                HttpContext context,
                                AuthorizationPolicy policy,
                                PolicyAuthorizationResult authorizeResult)
        {
            var claimsPrincipal = context.User;
            var _cacheService = context.RequestServices.GetService(typeof(ICacheService)) as ICacheService;
            //identifier of current jwt token
            var jwtIdentifier = claimsPrincipal.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            var jwtIdentifierValid = !string.IsNullOrWhiteSpace(jwtIdentifier) && await _cacheService.ExistsAsync(jwtIdentifier);

            //jwt identifier invalid means not authorized
            if (!jwtIdentifierValid)
            {
                context.Response.Headers.Add("WWW-Authenticate", JwtBearerDefaults.AuthenticationScheme);
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.CompleteAsync();
            }
            // Fallback to the default implementation.
            await DefaultHandler.HandleAsync(next, context, policy,
                                   authorizeResult);
        }
    }
}
