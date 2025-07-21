using AutoMapper;
using TelaDeLogin.Dtos;
using TelaDeLogin.Models;
using TelaDeLogin.Repositories;
using TelaDeLogin.Services.Implementations;

namespace TelaDeLogin.Services.Interfaces;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;
    private readonly PasswordService _passwordService;

    public UserService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UserService> logger,  PasswordService passwordService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
        _passwordService = passwordService;
    }

    public async Task CreateAccountAsync(UserCreateDto dto)
    {
        var user = _mapper.Map<User>(dto);
        user.Email = dto.Email.ToLower().Trim();
        user.Password = _passwordService.HashPassword(dto.Password);
        await _unitOfWork.Users.CreateUserAsync(user);
        await _unitOfWork.CommitAsync();
    }

    public async Task<User?> ValidateAsync(UserReadDto dto)
    {
        var user = await _unitOfWork.Users.GetUserAsync(dto.Email.ToLower().Trim());
        if (user == null) return null;
        bool password = _passwordService.ValidatePassword(dto.Password, user.Password);
        return password ? user : null;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        var user = await _unitOfWork.Users.GetUserByIdAsync(id);
        if (user == null) return null;
        return user;
    }
}