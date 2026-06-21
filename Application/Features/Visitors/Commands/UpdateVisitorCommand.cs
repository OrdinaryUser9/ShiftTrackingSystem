using Application.Features.Visitors.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Visitors.Commands;

public class UpdateVisitorCommand : IRequest<UpdateVisitorResponseDto>
{
    public int Id { get; set; }

    class UpdateVisitorCommandHandler : IRequestHandler<UpdateVisitorCommand, UpdateVisitorResponseDto>
    {
        private readonly IVisitorRepository _visitorRepository;
        private readonly IMapper _mapper;
        public UpdateVisitorCommandHandler(IVisitorRepository visitorRepository, IMapper mapper)
        {
            _visitorRepository = visitorRepository;
            _mapper = mapper;
        }

        public async Task<UpdateVisitorResponseDto> Handle(UpdateVisitorCommand request, CancellationToken cancellationToken)
        {
            var visitor = await _visitorRepository.GetByIdAsync(request.Id);
            if (visitor == null)
            {
                throw new ArgumentNullException(nameof(visitor), "Visitor cannot be null.");
            }
            await _visitorRepository.UpdateAsync(visitor);
            return _mapper.Map<UpdateVisitorResponseDto>(visitor);
        }
    }
}
