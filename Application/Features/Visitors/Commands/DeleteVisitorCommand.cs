using Application.Exceptions;
using Application.Features.Visitors.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Visitors.Commands;

public class DeleteVisitorCommand : IRequest<DeleteVisitorResponseDto>
{
    public int Id { get; set; }

    class DeleteVisitorCommandHandler : IRequestHandler<DeleteVisitorCommand, DeleteVisitorResponseDto>
    {
        private readonly IVisitorRepository _visitorRepository;
        private readonly IMapper _mapper;
        public DeleteVisitorCommandHandler(IVisitorRepository visitorRepository, IMapper mapper)
        {
            _visitorRepository = visitorRepository;
            _mapper = mapper;
        }
        public async Task<DeleteVisitorResponseDto> Handle(DeleteVisitorCommand request, CancellationToken cancellationToken)
        {
            var visitor = await _visitorRepository.GetByIdAsync(request.Id);
            if (visitor == null)
            {
                throw new NotFoundException("Couldn't delete your visitor, sorry");
            }
            await _visitorRepository.DeleteAsync(visitor);
            return _mapper.Map<DeleteVisitorResponseDto>(visitor);
        }
    }
}
