using Application.Exceptions;
using Application.Features.Handovers.DTOs;
using Application.Repositories;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Handovers.Commands;

public class UpdateHandoverCommand : IRequest<UpdateHandoverResponseDto>
{
    public int Id { get; set; }
    public string AcceptorNote { get; set; }
    public HandoverStatus Status { get; set; }

    class UpdateHandoverCommandHandler : IRequestHandler<UpdateHandoverCommand, UpdateHandoverResponseDto>
    {
        private readonly IHandoverRepository _handoverRepository;
        private readonly IReportRepository _reportRepository;
        private readonly IMapper _mapper;

        public UpdateHandoverCommandHandler(
            IHandoverRepository handoverRepository,
            IReportRepository reportRepository,
            IMapper mapper)
        {
            _handoverRepository = handoverRepository;
            _reportRepository = reportRepository;
            _mapper = mapper;
        }

        public async Task<UpdateHandoverResponseDto> Handle(
            UpdateHandoverCommand request,
            CancellationToken cancellationToken)
        {
            var handover = await _handoverRepository.GetByIdAsync(request.Id);
            if (handover == null)
                throw new NotFoundException("Handover not found.");

            handover.AcceptorNote = request.AcceptorNote;
            handover.Status = request.Status;

            await _handoverRepository.UpdateAsync(handover);

            // Change report status to IsApproved when handover is accepted
            if (request.Status == HandoverStatus.Accepted)
            {
                var report = await _reportRepository.GetByIdAsync(handover.ReportId);
                if (report != null)
                {
                    report.Status = ReportStatus.IsApproved;
                    await _reportRepository.UpdateAsync(report);
                }
            }

            return _mapper.Map<UpdateHandoverResponseDto>(handover);
        }
    }
}