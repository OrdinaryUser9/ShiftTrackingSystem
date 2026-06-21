using Application.Features.UserRoles.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.UserRoles.Commands;

public class UpdateUserRoleCommand : IRequest<UpdateUserRoleResponseDto>
{
    public int Id { get; set; }

    class UpdateUserRoleCommandHandler : IRequestHandler<UpdateUserRoleCommand, UpdateUserRoleResponseDto>
    {
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IMapper _mapper;
        public UpdateUserRoleCommandHandler(IUserRoleRepository userRoleRepository, IMapper mapper)
        {
            _userRoleRepository = userRoleRepository;
            _mapper = mapper;
        }

        public async Task<UpdateUserRoleResponseDto> Handle(UpdateUserRoleCommand request, CancellationToken cancellationToken)
        {
            var userRole = await _userRoleRepository.GetByIdAsync(request.Id);
            if (userRole == null)
            {
                throw new ArgumentNullException(nameof(userRole), "UserRole cannot be null.");
            }
            await _userRoleRepository.UpdateAsync(userRole);
            return _mapper.Map<UpdateUserRoleResponseDto>(userRole);
        }
    }
}
