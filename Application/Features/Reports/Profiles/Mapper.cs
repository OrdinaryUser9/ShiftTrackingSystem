using Application.Features.Reports.DTOs;
using AutoMapper;
using HandoverTrackingSystem.Models;

namespace Application.Features.Reports.Profiles;

public class Mapper : Profile
{
    public Mapper()
    {
        CreateMap<Report, GetReportByIdDto>()
            .ForMember(dest => dest.Visitors, opt => opt.MapFrom(src => src.Visitors))
            .ForMember(dest => dest.Handover, opt => opt.MapFrom(src => src.Handover));

        CreateMap<Report, CreateReportResponseDto>().ReverseMap();
        CreateMap<Report, UpdateReportResponseDto>().ReverseMap();
        CreateMap<Report, DeleteReportResponseDto>().ReverseMap();
    }
}