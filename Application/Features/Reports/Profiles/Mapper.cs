using Application.Features.Reports.DTOs;
using AutoMapper;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Reports.Profiles;

public class Mapper : Profile
{
    public Mapper()
    {
        CreateMap<GetReportByIdDto, Report>().ReverseMap();
        CreateMap<CreateReportResponseDto, Report>().ReverseMap();
        CreateMap<UpdateReportResponseDto, Report>().ReverseMap();
        CreateMap<DeleteReportResponseDto, Report>().ReverseMap();


        //CreateMap<IList<Report>, ReportList>()
        //    .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src));
    }
}
