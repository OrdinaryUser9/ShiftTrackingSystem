using Application.Features.Roles.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Roles.Commands;

public class UpdateRoleCommand : IRequest<UpdateRoleResponseDto>
{
    public int Id { get; set; }

    class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, UpdateRoleResponseDto>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;
        public UpdateRoleCommandHandler(IRoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        public async Task<UpdateRoleResponseDto> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        {
            var role = await _roleRepository.GetByIdAsync(request.Id);
            if (role == null)
            {
                throw new ArgumentNullException(nameof(role), "Role cannot be null.");
            }
            await _roleRepository.UpdateAsync(role);
            return _mapper.Map<UpdateRoleResponseDto>(role);
        }
    }
}
