using AutoMapper;
using ClearRoutine.BAL.DTOs;
using ClearRoutine.BAL.Interfaces;
using ClearRoutine.DAL.Entities;
using ClearRoutine.DAL.Interfaces;
using Microsoft.Extensions.Options;

namespace ClearRoutine.BAL.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtSettings _jwtSettings;
    
    public AuthService(
        IUserRepository userRepository,
        IMapper mapper,
        IJwtTokenService jwtTokenService,
        IOptions<JwtSettings> jwtSettings)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _jwtTokenService = jwtTokenService;
        _jwtSettings = jwtSettings.Value;
    }
    
    public async Task<RegisterResponseDto> RegisterAsnc(RegisterRequestDto request)
    {
        string email = request.Email.Trim().ToLowerInvariant();
        
        // check email is exist
        var existUser = await _userRepository.GetByEmailAsync(email);


        if (existUser != null)
        {
            throw new InvalidOperationException(
                "An account with this email already exists."
            );
        }
        // mapper
        var user = _mapper.Map<ApplicationUser>(request);
        
        // Normalize email and password
        user.Email =  email;
        user.FullName = request.FullName.Trim();
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        
        // Save User
        await _userRepository.AddAsync(user);
        return _mapper.Map<RegisterResponseDto>(user);
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        string email = request.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(email);

        if (user == null ||
            !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        // Generate JWT token.
        string token = _jwtTokenService.GenerateToken(
            user.Id,
            user.FullName,
            user.Email
        );

        // Calculate token expiration.
        DateTime expiresAt = DateTime.UtcNow.AddMinutes(
            _jwtSettings.ExpiresInMinutes
        );

        return new LoginResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            FullName = user.FullName,
            Email = user.Email
        };
    }
    
}