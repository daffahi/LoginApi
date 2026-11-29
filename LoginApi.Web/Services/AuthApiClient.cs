using System.Net.Http.Json;
using System.Text.Json;
using LoginApi.Web.Models;

namespace LoginApi.Web.Services
{
    public class AuthApiClient
    {
        private readonly HttpClient _httpClient;

        public AuthApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResult<RegisterResponse>> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/auth/register", request);
                return await ReadResultAsync<RegisterResponse>(response);

            }
            catch (HttpRequestException)
            {
                return ApiResult<RegisterResponse>.Failure("Unable to connect to the server.");
            }
        }

        public async Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);
                return await ReadResultAsync<LoginResponse>(response);

            }
            catch (HttpRequestException)
            {
                return ApiResult<LoginResponse>.Failure("Unable to connect to the server.");
            }
        }

        private static async Task<ApiResult<T>> ReadResultAsync<T>(HttpResponseMessage response)
        {
            try
            {
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<T>();
                    return ApiResult<T>.Success(data!);
                }
                else
                {
                    var error = await response.Content.ReadFromJsonAsync<ApiError>();
                    return ApiResult<T>.Failure(error?.Error ?? "An error occurred on the server.");
                }
            }
            catch
            {
                return ApiResult<T>.Failure("An error occurred on the server.");
            }
        }
    }
}
