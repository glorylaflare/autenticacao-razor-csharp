using AutoMapper;
using TelaDeLogin.Dtos;
using TelaDeLogin.Models;
using TelaDeLogin.ViewModels;

namespace TelaDeLogin.Profiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<UserCreateDto, User>();
        CreateMap<UserCreateViewModel, UserCreateDto>();
        
        CreateMap<UserReadDto, User>();
        CreateMap<LoginViewModel, UserReadDto>();
    }
}