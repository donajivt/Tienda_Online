using TiendaOnline.Models.Dto;
using TiendaOnline.Services.Contrac;
using TiendaOnline.Services.Contract;

namespace TiendaOnline.Services
{
    public class AuthServices : IAuthServices
    {
        private readonly IBaseService _baseService;

        public AuthServices(IBaseService baseService)
        {
            _baseService = baseService;
        }

        public async Task<ResponseDto> AssingRoleAsync(RegistrationRequestDto registrationRequestDto)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                ApiType = Utility.Utilities.ApiType.POST,
                Data = registrationRequestDto,
                Url = Utility.Utilities.AuthAPIBase + "/api/AuthApp/AssignRole"
            });
        }

        public async Task<ResponseDto> LoginAsync(LoginRequestDto loginRequestDto)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                ApiType = Utility.Utilities.ApiType.POST,
                Data = loginRequestDto,
                Url = Utility.Utilities.AuthAPIBase + "/api/AuthApp/login"
            });
        }

        public async Task<ResponseDto> RegisterAsync(RegistrationRequestDto registrationRequestDto)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                ApiType = Utility.Utilities.ApiType.POST,
                Data = registrationRequestDto,
                Url = Utility.Utilities.AuthAPIBase + "/api/AuthApp/register"
            });
        }
    }
}
