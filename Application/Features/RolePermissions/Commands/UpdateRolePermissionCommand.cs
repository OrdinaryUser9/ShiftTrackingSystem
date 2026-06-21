using Application.Features.RolePermissions.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.Commands;

public class UpdateRolePermissionCommand : IRequest<UpdateRolePermissionResponseDto>
{
    public int Id { get; set; }

    class UpdateRolePermissionCommandHandler : IRequestHandler<UpdateRolePermissionCommand, UpdateRolePermissionResponseDto>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IMapper _mapper;
        public UpdateRolePermissionCommandHandler(IRolePermissionRepository rolePermissionRepository, IMapper mapper)
        {
            _rolePermissionRepository = rolePermissionRepository;
            _mapper = mapper;
        }

        public async Task<UpdateRolePermissionResponseDto> Handle(UpdateRolePermissionCommand request, CancellationToken cancellationToken)
        {
            var rolePermission = await _rolePermissionRepository.GetByIdAsync(request.Id);
            if (rolePermission == null)
            {
                throw new ArgumentNullException(nameof(rolePermission), "RolePermission cannot be null.");
            }
            await _rolePermissionRepository.UpdateAsync(rolePermission);
            return _mapper.Map<UpdateRolePermissionResponseDto>(rolePermission);
        }
    }
}
