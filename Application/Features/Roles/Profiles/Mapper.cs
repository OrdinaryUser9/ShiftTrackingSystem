using Application.Features.Roles.DTOs;
using AutoMapper;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Roles.Profiles;

public class Mapper : Profile
{
    public Mapper()
    {
        CreateMap<GetRoleByIdDto, Role>().ReverseMap();
        CreateMap<CreateRoleResponseDto, Role>().ReverseMap();
        CreateMap<UpdateRoleResponseDto, Role>().ReverseMap();
        CreateMap<DeleteRoleResponseDto, Role>().ReverseMap();


        //CreateMap<IList<Role>, RoleList>()
        //    .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src));
    }
}
