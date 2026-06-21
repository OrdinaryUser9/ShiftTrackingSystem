using Application.Exceptions;
using Application.Features.Roles.DTOs;
using Application.Features.Roles.Queries;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Roles.Commands;

public class CreateRoleCommand : IRequest<CreateRoleResponseDto>
{
    public Role Role { get; set; }

    class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, CreateRoleResponseDto>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;
        public CreateRoleCommandHandler(IRoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }
        public async Task<CreateRoleResponseDto> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            var role = request.Role;
            if (role == null)
            {
                throw new ArgumentNullException(nameof(role), "Role cannot be null.");
            }
            await _roleRepository.AddAsync(role);
            return _mapper.Map<CreateRoleResponseDto>(role);
        }
    }
}
