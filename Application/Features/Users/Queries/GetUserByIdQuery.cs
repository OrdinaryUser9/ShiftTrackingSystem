using Application.Exceptions;
using Application.Features.Users.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Users.Queries;

public class GetUserByIdQuery : IRequest<GetUserByIdDto>

{
    public int Id { get; set; }

    class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, GetUserByIdDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public GetUserByIdQueryHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<GetUserByIdDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null || user.IsDeleted)
            {
                throw new NotFoundException($"User with Id {request.Id} not found.");
            }

            return _mapper.Map<GetUserByIdDto>(user);
        }
    }
}
