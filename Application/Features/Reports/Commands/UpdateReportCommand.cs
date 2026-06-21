using Application.Features.Reports.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Reports.Commands;

public class UpdateReportCommand : IRequest<UpdateReportResponseDto>
{
    public int Id { get; set; }

    class UpdateReportCommandHandler : IRequestHandler<UpdateReportCommand, UpdateReportResponseDto>
    {
        private readonly IReportRepository _reportRepository;
        private readonly IMapper _mapper;
        public UpdateReportCommandHandler(IReportRepository reportRepository, IMapper mapper)
        {
            _reportRepository = reportRepository;
            _mapper = mapper;
        }

        public async Task<UpdateReportResponseDto> Handle(UpdateReportCommand request, CancellationToken cancellationToken)
        {
            var report = await _reportRepository.GetByIdAsync(request.Id);
            if (report == null)
            {
                throw new ArgumentNullException(nameof(report), "Report cannot be null.");
            }
            await _reportRepository.UpdateAsync(report);
            return _mapper.Map<UpdateReportResponseDto>(report);
        }
    }
}
