using Application.Features.Permissions.DTOs;
using Application.Features.Permissions.DTOs;
using AutoMapper;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Permissions.Profiles;

public class Mapper : Profile
{
    public Mapper()
    {
        CreateMap<GetPermissionByIdDto, Permission>().ReverseMap();
        CreateMap<CreatePermissionResponseDto, Permission>().ReverseMap();
        CreateMap<UpdatePermissionResponseDto, Permission>().ReverseMap();
        CreateMap<DeletePermissionResponseDto, Permission>().ReverseMap();


        //CreateMap<IList<Permission>, PermissionList>()
        //    .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src));
    }
}
