using Application.Features.Roles.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.Roles.Queries;

public class GetRoleListQuery : IRequest<GetRoleListDto>
{
    public class GetRoleListQueryHandler : IRequestHandler<GetRoleListQuery, GetRoleListDto>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;

        public GetRoleListQueryHandler(IRoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        public async Task<GetRoleListDto> Handle(GetRoleListQuery request, CancellationToken cancellationToken)
        {
            var roles = await _roleRepository.GetAllAsync();

            var mappedRoles = _mapper.Map<IList<GetRoleByIdDto>>(roles.Where(q => !q.IsDeleted));

            return new GetRoleListDto
            {
                Items = mappedRoles
            };
        }
    }
}