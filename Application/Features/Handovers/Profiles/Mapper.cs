using Application.Features.Handovers.DTOs;
using AutoMapper;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Handovers.Profiles;

public class Mapper : Profile
{
    public Mapper()
    {
        CreateMap<GetHandoverByIdDto, Handover>().ReverseMap();
        CreateMap<CreateHandoverResponseDto, Handover>().ReverseMap();
        CreateMap<UpdateHandoverResponseDto, Handover>().ReverseMap();
        CreateMap<DeleteHandoverResponseDto, Handover>().ReverseMap();


        //CreateMap<IList<Handover>, HandoverList>()
        //    .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src));
    }
}
