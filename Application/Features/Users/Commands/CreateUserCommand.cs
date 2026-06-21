using Application.Exceptions;
using Application.Features.Users.DTOs;
using Application.Features.Users.Queries;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Users.Commands;

public class CreateUserCommand : IRequest<CreateUserResponseDto>
{
    public User User { get; set; }

    class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, CreateUserResponseDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public CreateUserCommandHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<CreateUserResponseDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = request.User;
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null.");
            }
            await _userRepository.AddAsync(user);
            return _mapper.Map<CreateUserResponseDto>(user);
        }
    }
}
