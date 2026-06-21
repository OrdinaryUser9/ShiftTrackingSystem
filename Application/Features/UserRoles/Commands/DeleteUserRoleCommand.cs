using Application.Exceptions;
using Application.Features.UserRoles.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.UserRoles.Commands;

public class DeleteUserRoleCommand : IRequest<DeleteUserRoleResponseDto>
{
    public int Id { get; set; }

    class DeleteUserRoleCommandHandler : IRequestHandler<DeleteUserRoleCommand, DeleteUserRoleResponseDto>
    {
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IMapper _mapper;
        public DeleteUserRoleCommandHandler(IUserRoleRepository userRoleRepository, IMapper mapper)
        {
            _userRoleRepository = userRoleRepository;
            _mapper = mapper;
        }
        public async Task<DeleteUserRoleResponseDto> Handle(DeleteUserRoleCommand request, CancellationToken cancellationToken)
        {
            var userRole = await _userRoleRepository.GetByIdAsync(request.Id);
            if (userRole == null)
            {
                throw new NotFoundException("Couldn't find it, sorry");
            }
            await _userRoleRepository.DeleteAsync(userRole);
            return _mapper.Map<DeleteUserRoleResponseDto>(userRole);
        }
    }
}
