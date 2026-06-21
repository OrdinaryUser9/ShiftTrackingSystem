using Application.Features.Permissions.DTOs;
using Application.Features.Reports.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.Reports.Queries;

public class GetPermissionListQuery : IRequest<GetPermissionListDto>
{
    public class GetReportListQueryHandler : IRequestHandler<GetPermissionListQuery, GetPermissionListDto>
    {
        private readonly IReportRepository _permissionRepository;
        private readonly IMapper _mapper;

        public GetReportListQueryHandler(IReportRepository permissionRepository, IMapper mapper)
        {
            _permissionRepository = permissionRepository;
            _mapper = mapper;
        }

        public async Task<GetPermissionListDto> Handle(GetPermissionListQuery request, CancellationToken cancellationToken)
        {
            var permissions = await _permissionRepository.GetAllAsync();

            var mappedReports = _mapper.Map<IList<GetPermissionByIdDto>>(permissions);

            return new GetPermissionListDto
            {
                Items = mappedReports
            };
        }
    }
}