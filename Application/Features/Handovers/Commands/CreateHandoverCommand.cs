using Application.Features.Handovers.DTOs;
using Application.Repositories;
using AutoMapper;
using Domain.Enums;
using HandoverTrackingSystem.Models;
using MediatR;

namespace Application.Features.Handovers.Commands;

public class CreateHandoverCommand : IRequest<CreateHandoverResponseDto>
{
    public Handover Handover { get; set; }

    class CreateHandoverCommandHandler : IRequestHandler<CreateHandoverCommand, CreateHandoverResponseDto>
    {
        private readonly IHandoverRepository _handoverRepository;
        private readonly IReportRepository _reportRepository;
        private readonly IMapper _mapper;

        public CreateHandoverCommandHandler(
            IHandoverRepository handoverRepository,
            IReportRepository reportRepository,
            IMapper mapper)
        {
            _handoverRepository = handoverRepository;
            _reportRepository = reportRepository;
            _mapper = mapper;
        }

        public async Task<CreateHandoverResponseDto> Handle(
            CreateHandoverCommand request,
            CancellationToken cancellationToken)
        {
            var handover = request.Handover;
            if (handover == null)
                throw new ArgumentNullException(nameof(handover), "Handover cannot be null.");

            // Save the handover
            await _handoverRepository.AddAsync(handover);

            // Change report status to IsSubmitted
            var report = await _reportRepository.GetByIdAsync(handover.ReportId);
            if (report != null)
            {
                report.Status = ReportStatus.IsSubmitted;
                await _reportRepository.UpdateAsync(report);
            }

            return _mapper.Map<CreateHandoverResponseDto>(handover);
        }
    }
}