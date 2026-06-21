using Application.Exceptions;
using Application.Features.Reports.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Reports.Commands;

public class DeleteReportCommand : IRequest<DeleteReportResponseDto>
{
    public int Id { get; set; }

    class DeleteReportCommandHandler : IRequestHandler<DeleteReportCommand, DeleteReportResponseDto>
    {
        private readonly IReportRepository _reportRepository;
        private readonly IMapper _mapper;
        public DeleteReportCommandHandler(IReportRepository reportRepository, IMapper mapper)
        {
            _reportRepository = reportRepository;
            _mapper = mapper;
        }
        public async Task<DeleteReportResponseDto> Handle(DeleteReportCommand request, CancellationToken cancellationToken)
        {
            var report = await _reportRepository.GetByIdAsync(request.Id);
            if (report == null)
            {
                throw new NotFoundException("Couldn't find it, sorry");
            }
            await _reportRepository.DeleteAsync(report);
            return _mapper.Map<DeleteReportResponseDto>(report);
        }
    }
}
