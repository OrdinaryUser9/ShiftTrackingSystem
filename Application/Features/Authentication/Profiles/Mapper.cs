using Application.Features.Authentication.DTOs;
using Application.Features.Users.DTOs;
using AutoMapper;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Authentication.Profiles;

public class Mapper : Profile
{
    public Mapper()
    {
        CreateMap<UserLoginDto, User>().ReverseMap();
        CreateMap<UserLoginResponseDto, User>().ReverseMap();

        //CreateMap<IList<User>, UserList>()
        //    .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src));
    }
}
