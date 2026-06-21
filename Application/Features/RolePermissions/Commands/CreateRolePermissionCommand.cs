using Application.Exceptions;
using Application.Features.RolePermissions.DTOs;
using Application.Features.RolePermissions.Queries;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.Commands;

public class CreateRolePermissionCommand : IRequest<CreateRolePermissionResponseDto>
{
    public RolePermission RolePermission { get; set; }

    class CreateRolePermissionCommandHandler : IRequestHandler<CreateRolePermissionCommand, CreateRolePermissionResponseDto>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IMapper _mapper;
        public CreateRolePermissionCommandHandler(IRolePermissionRepository rolePermissionRepository, IMapper mapper)
        {
            _rolePermissionRepository = rolePermissionRepository;
            _mapper = mapper;
        }
        public async Task<CreateRolePermissionResponseDto> Handle(CreateRolePermissionCommand request, CancellationToken cancellationToken)
        {
            var rolePermission = request.RolePermission;
            if (rolePermission == null)
            {
                throw new ArgumentNullException(nameof(rolePermission), "RolePermission cannot be null.");
            }
            await _rolePermissionRepository.AddAsync(rolePermission);
            return _mapper.Map<CreateRolePermissionResponseDto>(rolePermission);
        }
    }
}
