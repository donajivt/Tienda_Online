using System.Text.Json;
using TiendaOnline.Models;
using TiendaOnline.Models.Dto;

namespace TiendaOnline.Services
{
    public class AuthApiService
    {
        private readonly HttpClient _httpClient;

        public AuthApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:7197/api/AuthApp/");
        }

        public async Task<bool> RegisterUserAsync(RegistrationRequestDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("register", new RegistrationRequestDto
            {
                Email = model.Email,
                Name = model.Name,
                Password = model.Password,
                PhoneNumber = model.PhoneNumber,
                Role = "User"
            });

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AssignRoleAsync(string email, string role)
        {
            var response = await _httpClient.PostAsJsonAsync("AssignRole", new RegistrationRequestDto
            {
                Email = email,
                Role = role
            });

            return response.IsSuccessStatusCode;
        }

        public async Task<LoginResponseDto?> LoginUserAsync(LoginRequestDto login)
        {
            var response = await _httpClient.PostAsJsonAsync("login", login);
            if (!response.IsSuccessStatusCode) return null;

            var result = await response.Content.ReadFromJsonAsync<ResponseDto>();
            return JsonSerializer.Deserialize<LoginResponseDto>(
                result?.Result?.ToString() ?? string.Empty,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
