using Application.Exceptions;
using Application.Features.RolePermissions.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.Queries;

public class GetRolePermissionByIdQuery : IRequest<GetRolePermissionByIdDto>

{
    public int Id { get; set; }

    class GetRolePermissionByIdQueryHandler : IRequestHandler<GetRolePermissionByIdQuery, GetRolePermissionByIdDto>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IMapper _mapper;
        public GetRolePermissionByIdQueryHandler(IRolePermissionRepository rolePermissionRepository, IMapper mapper)
        {
            _rolePermissionRepository = rolePermissionRepository;
            _mapper = mapper;
        }

        public async Task<GetRolePermissionByIdDto> Handle(GetRolePermissionByIdQuery request, CancellationToken cancellationToken)
        {
            var rolePermission = await _rolePermissionRepository.GetByIdAsync(request.Id);
            if (rolePermission == null && !rolePermission.IsDeleted)
            {
                throw new NotFoundException($"RolePermission with Id {request.Id} not found.");
            }

            return _mapper.Map<GetRolePermissionByIdDto>(rolePermission);
        }
    }
}
