using Application.Features.Permissions.DTOs;
using Application.Features.Permissions.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.Permissions.Queries;

public class GetPermissionListQuery : IRequest<GetPermissionListDto>
{
    public class GetPermissionListQueryHandler : IRequestHandler<GetPermissionListQuery, GetPermissionListDto>
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly IMapper _mapper;

        public GetPermissionListQueryHandler(IPermissionRepository permissionRepository, IMapper mapper)
        {
            _permissionRepository = permissionRepository;
            _mapper = mapper;
        }

        public async Task<GetPermissionListDto> Handle(GetPermissionListQuery request, CancellationToken cancellationToken)
        {
            var permissions = await _permissionRepository.GetAllAsync();

            var mappedPermissions = _mapper.Map<IList<GetPermissionByIdDto>>(permissions.Where(q => !q.IsDeleted));

            return new GetPermissionListDto
            {
                Items = mappedPermissions
            };
        }
    }
}