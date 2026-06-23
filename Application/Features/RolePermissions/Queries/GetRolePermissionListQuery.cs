using Application.Features.RolePermissions.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.RolePermissions.Queries;

public class GetRolePermissionListQuery : IRequest<GetRolePermissionListDto>
{
    public class GetRolePermissionListQueryHandler : IRequestHandler<GetRolePermissionListQuery, GetRolePermissionListDto>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IMapper _mapper;

        public GetRolePermissionListQueryHandler(IRolePermissionRepository rolePermissionRepository, IMapper mapper)
        {
            _rolePermissionRepository = rolePermissionRepository;
            _mapper = mapper;
        }

        public async Task<GetRolePermissionListDto> Handle(GetRolePermissionListQuery request, CancellationToken cancellationToken)
        {
            var rolePermissions = await _rolePermissionRepository.GetAllAsync();

            var mappedRolePermissions = _mapper.Map<IList<GetRolePermissionByIdDto>>(rolePermissions.Where(q => !q.IsDeleted));

            return new GetRolePermissionListDto
            {
                Items = mappedRolePermissions
            };
        }
    }
}