using LoginApi.Application.Common;
using LoginApi.Application.DTOs;
using LoginApi.Application.Interfaces;

namespace LoginApi.Api.Endpoints.Auth
{
    public static class LoginEndpoint
    {
        public static IEndpointRouteBuilder MapLoginEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("api/auth/login", HandleAsync)
                .WithName("Login")
                .WithTags("Auth")
                .Produces<LoginResponse>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);

            return app;
        }

        private static async Task<IResult> HandleAsync(
            LoginRequest request, IAuthService authService, CancellationToken cancellationToken)
        {
            var result = await authService.LoginAsync(request, cancellationToken);

            if (result.IsSuccess)
                return Results.Ok(result.Value);

            return result.ErrorType switch
            {
                ErrorType.Unauthorized => Results.Json(
                    new { error = result.Error }, statusCode: StatusCodes.Status401Unauthorized), 
                _=> Results.BadRequest(new { error = result.Error})
            };
        }
    }
}
