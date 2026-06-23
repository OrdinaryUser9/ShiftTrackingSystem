using Application.Features.Reports.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.Reports.Queries;

public class GetReportListQuery : IRequest<GetReportListDto>
{
    public class GetReportListQueryHandler : IRequestHandler<GetReportListQuery, GetReportListDto>
    {
        private readonly IReportRepository _reportRepository;
        private readonly IMapper _mapper;

        public GetReportListQueryHandler(IReportRepository reportRepository, IMapper mapper)
        {
            _reportRepository = reportRepository;
            _mapper = mapper;
        }

        public async Task<GetReportListDto> Handle(GetReportListQuery request, CancellationToken cancellationToken)
        {
            var reports = await _reportRepository.GetAllAsync();

            var mappedReports = _mapper.Map<IList<GetReportByIdDto>>(reports.Where(q => !q.IsDeleted));

            return new GetReportListDto
            {
                Items = mappedReports
            };
        }
    }
}