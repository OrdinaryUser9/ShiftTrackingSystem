using Application.Features.Shifts.DTOs;
using AutoMapper;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Shifts.Profiles;

public class Mapper : Profile
{
    public Mapper()
    {
        CreateMap<GetShiftByIdDto, Shift>().ReverseMap();
        CreateMap<CreateShiftResponseDto, Shift>().ReverseMap();
        CreateMap<UpdateShiftResponseDto, Shift>().ReverseMap();
        CreateMap<DeleteShiftResponseDto, Shift>().ReverseMap();


        //CreateMap<IList<Shift>, ShiftList>()
        //    .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src));
    }
}
