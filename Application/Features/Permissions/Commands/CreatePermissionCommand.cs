using Application.Exceptions;
using Application.Features.Permissions.DTOs;
using Application.Features.Permissions.Queries;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Permissions.Commands;

public class CreatePermissionCommand : IRequest<CreatePermissionResponseDto>
{
    public Permission Permission { get; set; }

    class CreatePermissionCommandHandler : IRequestHandler<CreatePermissionCommand, CreatePermissionResponseDto>
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly IMapper _mapper;
        public CreatePermissionCommandHandler(IPermissionRepository permissionRepository, IMapper mapper)
        {
            _permissionRepository = permissionRepository;
            _mapper = mapper;
        }
        public async Task<CreatePermissionResponseDto> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
        {
            var permission = request.Permission;
            if (permission == null)
            {
                throw new ArgumentNullException(nameof(permission), "Permission cannot be null.");
            }
            await _permissionRepository.AddAsync(permission);
            return _mapper.Map<CreatePermissionResponseDto>(permission);
        }
    }
}
