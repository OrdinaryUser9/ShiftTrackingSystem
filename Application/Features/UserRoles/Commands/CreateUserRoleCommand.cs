using Application.Exceptions;
using Application.Features.UserRoles.DTOs;
using Application.Features.UserRoles.Queries;
using Application.Repositories;
using AutoMapper;
using Domain.Entities;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.UserRoles.Commands;

public class CreateUserRoleCommand : IRequest<CreateUserRoleResponseDto>
{
    public UserRole UserRole { get; set; }

    class CreateUserRoleCommandHandler : IRequestHandler<CreateUserRoleCommand, CreateUserRoleResponseDto>
    {
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IMapper _mapper;
        public CreateUserRoleCommandHandler(IUserRoleRepository userRoleRepository, IMapper mapper)
        {
            _userRoleRepository = userRoleRepository;
            _mapper = mapper;
        }
        public async Task<CreateUserRoleResponseDto> Handle(CreateUserRoleCommand request, CancellationToken cancellationToken)
        {
            var userRole = request.UserRole;
            if (userRole == null)
            {
                throw new ArgumentNullException(nameof(userRole), "UserRole cannot be null.");
            }
            await _userRoleRepository.AddAsync(userRole);
            return _mapper.Map<CreateUserRoleResponseDto>(userRole);
        }
    }
}
