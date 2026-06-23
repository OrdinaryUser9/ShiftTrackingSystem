using Application.Exceptions;
using Application.Features.Permissions.DTOs;
using Application.Features.Reports.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Permissions.Queries;

public class GetPermissionByIdQuery : IRequest<GetPermissionByIdDto>

{
    public int Id { get; set; }

    class GetPermissionByIdQueryHandler : IRequestHandler<GetPermissionByIdQuery, GetPermissionByIdDto>
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly IMapper _mapper;
        public GetPermissionByIdQueryHandler(IPermissionRepository permissionRepository, IMapper mapper)
        {
            _permissionRepository = permissionRepository;
            _mapper = mapper;
        }

        public async Task<GetPermissionByIdDto> Handle(GetPermissionByIdQuery request, CancellationToken cancellationToken)
        {
            var permission = await _permissionRepository.GetByIdAsync(request.Id);
            if (permission == null && !permission.IsDeleted)
            {
                throw new NotFoundException($"Permission with Id {request.Id} not found.");
            }

            return _mapper.Map<GetPermissionByIdDto>(permission);
        }
    }
}
