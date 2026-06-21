using Application.Features.RolePermissions.DTOs;
using AutoMapper;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.Profiles;

public class Mapper : Profile
{
    public Mapper()
    {
        CreateMap<GetRolePermissionByIdDto, RolePermission>().ReverseMap();
        CreateMap<CreateRolePermissionResponseDto, RolePermission>().ReverseMap();
        CreateMap<UpdateRolePermissionResponseDto, RolePermission>().ReverseMap();
        CreateMap<DeleteRolePermissionResponseDto, RolePermission>().ReverseMap();


        //CreateMap<IList<RolePermission>, RolePermissionList>()
        //    .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src));
    }
}
