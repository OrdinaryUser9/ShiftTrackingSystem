using Application.Exceptions;
using Application.Features.Visitors.DTOs;
using Application.Features.Visitors.Queries;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Visitors.Commands;

public class CreateVisitorCommand : IRequest<CreateVisitorResponseDto>
{
    public Visitor Visitor { get; set; }

    class CreateVisitorCommandHandler : IRequestHandler<CreateVisitorCommand, CreateVisitorResponseDto>
    {
        private readonly IVisitorRepository _visitorRepository;
        private readonly IMapper _mapper;
        public CreateVisitorCommandHandler(IVisitorRepository visitorRepository, IMapper mapper)
        {
            _visitorRepository = visitorRepository;
            _mapper = mapper;
        }
        public async Task<CreateVisitorResponseDto> Handle(CreateVisitorCommand request, CancellationToken cancellationToken)
        {
            var visitor = request.Visitor;
            if (visitor == null)
            {
                throw new ArgumentNullException(nameof(visitor), "Visitor cannot be null.");
            }
            await _visitorRepository.AddAsync(visitor);
            return _mapper.Map<CreateVisitorResponseDto>(visitor);
        }
    }
}
