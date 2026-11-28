using LoginApi.Application.Common;
using LoginApi.Application.DTOs;
using LoginApi.Application.Interfaces;

namespace LoginApi.Api.Endpoints.Auth
{
    public static class RegisterEndpoint
    {
        public static IEndpointRouteBuilder MapRegisterEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/auth/register", HandleAsync)
                .WithName("Register")
                .WithTags("Auth")
                .Produces<RegisterResponse>(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status409Conflict);

            return app;
        }

        private static async Task<IResult> HandleAsync(RegisterRequest request, IAuthService authService, CancellationToken cancellationToken)
        {
            var result = await authService.RegisterAsync(request, cancellationToken);

            if (result.IsSuccess)
            {
                return Results.Created($"/api/users/{result.Value!.Id}", result.Value);
            }

            return result.ErrorType == ErrorType.Conflict
                ? Results.Conflict(new { error = result.Error })
                : Results.BadRequest(new { error = result.Error });
        }
    }
}
