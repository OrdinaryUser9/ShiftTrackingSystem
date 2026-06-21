using Application.Features.Permissions.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Permissions.Commands;

public class UpdatePermissionCommand : IRequest<UpdatePermissionResponseDto>
{
    public int Id { get; set; }

    class UpdatePermissionCommandHandler : IRequestHandler<UpdatePermissionCommand, UpdatePermissionResponseDto>
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly IMapper _mapper;
        public UpdatePermissionCommandHandler(IPermissionRepository permissionRepository, IMapper mapper)
        {
            _permissionRepository = permissionRepository;
            _mapper = mapper;
        }

        public async Task<UpdatePermissionResponseDto> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
        {
            var permission = await _permissionRepository.GetByIdAsync(request.Id);
            if (permission == null)
            {
                throw new ArgumentNullException(nameof(permission), "Permission cannot be null.");
            }
            await _permissionRepository.UpdateAsync(permission);
            return _mapper.Map<UpdatePermissionResponseDto>(permission);
        }
    }
}
