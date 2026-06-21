using Application.Exceptions;
using Application.Features.Reports.DTOs;
using Application.Features.Reports.Queries;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Reports.Commands;

public class CreateReportCommand : IRequest<CreateReportResponseDto>
{
    public Report Report { get; set; }

    class CreateReportCommandHandler : IRequestHandler<CreateReportCommand, CreateReportResponseDto>
    {
        private readonly IReportRepository _reportRepository;
        private readonly IMapper _mapper;
        public CreateReportCommandHandler(IReportRepository reportRepository, IMapper mapper)
        {
            _reportRepository = reportRepository;
            _mapper = mapper;
        }
        public async Task<CreateReportResponseDto> Handle(CreateReportCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            if (report == null)
            {
                throw new ArgumentNullException(nameof(report), "Report cannot be null.");
            }
            await _reportRepository.AddAsync(report);
            return _mapper.Map<CreateReportResponseDto>(report);
        }
    }
}
