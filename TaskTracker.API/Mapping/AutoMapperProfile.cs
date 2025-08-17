using AutoMapper;
using TaskTracker.API.Models;
using TaskTracker.Shared.DTOs;

namespace TaskTracker.API.Mapping;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<TaskItem, TaskDto>().ReverseMap();
        // Auth: DTO -> доменная модель
        CreateMap<UserRegisterDto, User>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.PasswordHash, opt => opt.Ignore()); // хэш ставит сервис
        CreateMap<User, UserLoginDto>().ReverseMap();
    }
}
