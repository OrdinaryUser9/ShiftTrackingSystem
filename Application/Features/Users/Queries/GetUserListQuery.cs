using Application.Features.Users.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.Users.Queries;

public class GetUserListQuery : IRequest<GetUserListDto>
{
    public class GetUserListQueryHandler : IRequestHandler<GetUserListQuery, GetUserListDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetUserListQueryHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<GetUserListDto> Handle(GetUserListQuery request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetAllAsync();

            var mappedUsers = _mapper.Map<IList<GetUserByIdDto>>(users.Where(q => !q.IsDeleted));

            return new GetUserListDto
            {
                Items = mappedUsers
            };
        }
    }
}