using admin_dashboard_dotnet_backend.Domain.Models;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;
using admin_dashboard_dotnet_backend.infrastructure.entry_point.Dtos;
using AutoMapper;

namespace admin_dashboard_dotnet_backend.Utilities.Mappers;

public class UserMappers: Profile {
    
    public UserMappers() {
        
        CreateMap<CreateUserDto, UserModel>()
            .ForMember(dest => 
                    dest.Role, opt => opt.MapFrom(_ => RoleEnum.USER));
        
        CreateMap<UserModel, User>()
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => (int)src.Role))
            .ForMember(dest => dest.Role, opt => opt.Ignore());

        CreateMap<User, UserModel>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.RoleId));
        
    }
}