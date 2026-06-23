using Application.Exceptions;
using Application.Features.UserRoles.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.UserRoles.Queries;

public class GetUserRoleByIdQuery : IRequest<GetUserRoleByIdDto>

{
    public int Id { get; set; }

    class GetUserRoleByIdQueryHandler : IRequestHandler<GetUserRoleByIdQuery, GetUserRoleByIdDto>
    {
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IMapper _mapper;
        public GetUserRoleByIdQueryHandler(IUserRoleRepository userRoleRepository, IMapper mapper)
        {
            _userRoleRepository = userRoleRepository;
            _mapper = mapper;
        }

        public async Task<GetUserRoleByIdDto> Handle(GetUserRoleByIdQuery request, CancellationToken cancellationToken)
        {
            var userRole = await _userRoleRepository.GetByIdAsync(request.Id);
            if (userRole == null && !userRole.IsDeleted)
            {
                throw new NotFoundException($"UserRole with Id {request.Id} not found.");
            }

            return _mapper.Map<GetUserRoleByIdDto>(userRole);
        }
    }
}
