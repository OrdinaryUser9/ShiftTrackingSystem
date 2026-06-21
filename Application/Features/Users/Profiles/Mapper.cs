using Application.Features.Users.DTOs;
using AutoMapper;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Users.Profiles;

public class Mapper : Profile
{
    public Mapper()
    {
        CreateMap<GetUserByIdDto, User>().ReverseMap();
        CreateMap<CreateUserResponseDto, User>().ReverseMap();
        CreateMap<UpdateUserResponseDto, User>().ReverseMap();
        CreateMap<DeleteUserResponseDto, User>().ReverseMap();


        //CreateMap<IList<User>, UserList>()
        //    .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src));
    }
}
