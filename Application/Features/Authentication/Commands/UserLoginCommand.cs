using Application.Exceptions;
using Application.Features.Authentication.DTOs;
using Application.Features.Users.Commands;
using Application.Features.Users.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Authentication.Commands;

public class UserLoginCommand : IRequest<UserLoginResponseDto>
{
    public UserLoginDto UserLoginDto { get; set; }

    class UserLoginCommandHandler : IRequestHandler<UserLoginCommand, UserLoginResponseDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public UserLoginCommandHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<UserLoginResponseDto> Handle(UserLoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.UserLoginDto.Email);
            if (user == null)
            {
                throw new NotFoundException("User not found");
            }

            var checkedUser = await _userRepository.CheckUserInDb(request.UserLoginDto.Email, request.UserLoginDto.Password);
            if (checkedUser == false)
            {
                throw new NotFoundException("Wrong email or password");
            }
            var mappedUser = _mapper.Map<UserLoginResponseDto>(user);
            mappedUser.IsAuthorized = checkedUser;

            return mappedUser;
        }
    }
}

