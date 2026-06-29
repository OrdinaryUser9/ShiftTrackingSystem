using Application.Exceptions;
using Application.Features.Reports.DTOs;
using Application.Repositories;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Reports.Commands;

public class UpdateReportCommand : IRequest<UpdateReportResponseDto>
{
    public int Id { get; set; }
    public string Note { get; set; }
    public ReportStatus Status { get; set; }
    // public int ShiftId { get; set; }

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
                throw new NotFoundException("Report not found.");

            if (report.Status == ReportStatus.IsSubmitted)
                throw new InvalidOperationException("Submitted reports cannot be edited.");

            report.Note = request.Note;
            report.Status = request.Status;

            await _reportRepository.UpdateAsync(report);
            return _mapper.Map<UpdateReportResponseDto>(report);
        }
    }
}