using ClearRoutine.BAL.DTOs;

namespace ClearRoutine.BAL.Interfaces;

public interface IAuthService
{
    Task<RegisterResponseDto> RegisterAsnc(RegisterRequestDto request);
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
}