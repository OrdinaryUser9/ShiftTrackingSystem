using Application.Features.Visitors.DTOs;
using AutoMapper;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Visitors.Profiles;

public class Mapper : Profile
{
    public Mapper()
    {
        CreateMap<GetVisitorByIdDto, Visitor>().ReverseMap();
        CreateMap<CreateVisitorResponseDto, Visitor>().ReverseMap();
        CreateMap<UpdateVisitorResponseDto, Visitor>().ReverseMap();
        CreateMap<DeleteVisitorResponseDto, Visitor>().ReverseMap();


        //CreateMap<IList<Visitor>, VisitorList>()
        //    .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src));
    }
}
