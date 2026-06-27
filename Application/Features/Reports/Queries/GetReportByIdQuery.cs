using Application.Exceptions;
using Application.Features.Reports.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Reports.Queries;

public class GetReportByIdQuery : IRequest<GetReportByIdDto>

{
    public int Id { get; set; }

    class GetReportByIdQueryHandler : IRequestHandler<GetReportByIdQuery, GetReportByIdDto>
    {
        private readonly IReportRepository _reportRepository;
        private readonly IMapper _mapper;
        public GetReportByIdQueryHandler(IReportRepository reportRepository, IMapper mapper)
        {
            _reportRepository = reportRepository;
            _mapper = mapper;
        }

        public async Task<GetReportByIdDto> Handle(GetReportByIdQuery request, CancellationToken cancellationToken)
        {
            var report = await _reportRepository.GetByIdWithVisitorsAsync(request.Id);
            if (report == null || report.IsDeleted)
            {
                throw new NotFoundException($"Report with Id {request.Id} not found.");
            }

            return _mapper.Map<GetReportByIdDto>(report);
        }
    }
}
