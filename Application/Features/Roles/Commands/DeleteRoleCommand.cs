using Application.Exceptions;
using Application.Features.Roles.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Roles.Commands;

public class DeleteRoleCommand : IRequest<DeleteRoleResponseDto>
{
    public int Id { get; set; }

    class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, DeleteRoleResponseDto>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;
        public DeleteRoleCommandHandler(IRoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }
        public async Task<DeleteRoleResponseDto> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            var role = await _roleRepository.GetByIdAsync(request.Id);
            if (role == null)
            {
                throw new NotFoundException("Couldn't find it, sorry");
            }
            await _roleRepository.DeleteAsync(role);
            return _mapper.Map<DeleteRoleResponseDto>(role);
        }
    }
}
