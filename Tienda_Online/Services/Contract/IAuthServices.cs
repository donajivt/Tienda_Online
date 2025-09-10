using TiendaOnline.Models.Dto;

namespace TiendaOnline.Services.Contrac
{
    public interface IAuthServices
    {
        Task<ResponseDto> LoginAsync(LoginRequestDto loginRequestDto);
        Task<ResponseDto> RegisterAsync( RegistrationRequestDto registrationRequestDto);

        Task<ResponseDto> AssingRoleAsync(RegistrationRequestDto registrationRequestDto);
    }
}
