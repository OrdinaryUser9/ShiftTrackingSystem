using Application.Features.Users.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Users.Commands;

public class UpdateUserCommand : IRequest<UpdateUserResponseDto>
{
    public int Id { get; set; }

    class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UpdateUserResponseDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public UpdateUserCommandHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UpdateUserResponseDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null.");
            }
            await _userRepository.UpdateAsync(user);
            return _mapper.Map<UpdateUserResponseDto>(user);
        }
    }
}
