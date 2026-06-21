using Application.Exceptions;
using Application.Features.Permissions.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Permissions.Commands;

public class DeletePermissionCommand : IRequest<DeletePermissionResponseDto>
{
    public int Id { get; set; }

    class DeletePermissionCommandHandler : IRequestHandler<DeletePermissionCommand, DeletePermissionResponseDto>
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly IMapper _mapper;
        public DeletePermissionCommandHandler(IPermissionRepository permissionRepository, IMapper mapper)
        {
            _permissionRepository = permissionRepository;
            _mapper = mapper;
        }
        public async Task<DeletePermissionResponseDto> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
        {
            var permission = await _permissionRepository.GetByIdAsync(request.Id);
            if (permission == null)
            {
                throw new NotFoundException("Couldn't find it, sorry");
            }
            await _permissionRepository.DeleteAsync(permission);
            return _mapper.Map<DeletePermissionResponseDto>(permission);
        }
    }
}
