using Application.Exceptions;
using Application.Features.RolePermissions.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.Commands;

public class DeleteRolePermissionCommand : IRequest<DeleteRolePermissionResponseDto>
{
    public int Id { get; set; }

    class DeleteRolePermissionCommandHandler : IRequestHandler<DeleteRolePermissionCommand, DeleteRolePermissionResponseDto>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IMapper _mapper;
        public DeleteRolePermissionCommandHandler(IRolePermissionRepository rolePermissionRepository, IMapper mapper)
        {
            _rolePermissionRepository = rolePermissionRepository;
            _mapper = mapper;
        }
        public async Task<DeleteRolePermissionResponseDto> Handle(DeleteRolePermissionCommand request, CancellationToken cancellationToken)
        {
            var rolePermission = await _rolePermissionRepository.GetByIdAsync(request.Id);
            if (rolePermission == null)
            {
                throw new NotFoundException("Couldn't find it, sorry");
            }
            await _rolePermissionRepository.DeleteAsync(rolePermission);
            return _mapper.Map<DeleteRolePermissionResponseDto>(rolePermission);
        }
    }
}
