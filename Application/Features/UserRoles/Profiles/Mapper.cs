using Application.Features.UserRoles.DTOs;
using AutoMapper;
using Domain.Entities;
using HandoverTrackingSystem.Models;

using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.UserRoles.Profiles;

public class Mapper : Profile
{
    public Mapper()
    {
        CreateMap<GetUserRoleByIdDto, UserRole>().ReverseMap();
        CreateMap<CreateUserRoleResponseDto, UserRole>().ReverseMap();
        CreateMap<UpdateUserRoleResponseDto, UserRole>().ReverseMap();
        CreateMap<DeleteUserRoleResponseDto, UserRole>().ReverseMap();


        //CreateMap<IList<UserRole>, UserRoleList>()
        //    .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src));
    }
}
