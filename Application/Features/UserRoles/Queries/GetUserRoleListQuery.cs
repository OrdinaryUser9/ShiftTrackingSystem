using Application.Features.UserRoles.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.UserRoles.Queries;

public class GetUserRoleListQuery : IRequest<GetUserRoleListDto>
{
    public class GetUserRoleListQueryHandler : IRequestHandler<GetUserRoleListQuery, GetUserRoleListDto>
    {
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IMapper _mapper;

        public GetUserRoleListQueryHandler(IUserRoleRepository userRoleRepository, IMapper mapper)
        {
            _userRoleRepository = userRoleRepository;
            _mapper = mapper;
        }

        public async Task<GetUserRoleListDto> Handle(GetUserRoleListQuery request, CancellationToken cancellationToken)
        {
            var userRoles = await _userRoleRepository.GetAllAsync();

            var mappedUserRoles = _mapper.Map<IList<GetUserRoleByIdDto>>(userRoles.Where(q => !q.IsDeleted));

            return new GetUserRoleListDto
            {
                Items = mappedUserRoles
            };
        }
    }
}