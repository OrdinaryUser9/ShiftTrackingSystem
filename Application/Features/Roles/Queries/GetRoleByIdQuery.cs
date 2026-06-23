using Application.Exceptions;
using Application.Features.Roles.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Roles.Queries;

public class GetRoleByIdQuery : IRequest<GetRoleByIdDto>

{
    public int Id { get; set; }

    class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, GetRoleByIdDto>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;
        public GetRoleByIdQueryHandler(IRoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        public async Task<GetRoleByIdDto> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {
            var role = await _roleRepository.GetByIdAsync(request.Id);
            if (role == null && !role.IsDeleted)
            {
                throw new NotFoundException($"Role with Id {request.Id} not found.");
            }

            return _mapper.Map<GetRoleByIdDto>(role);
        }
    }
}
