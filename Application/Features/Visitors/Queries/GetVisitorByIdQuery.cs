using Application.Exceptions;
using Application.Features.Visitors.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Visitors.Queries;

public class GetVisitorByIdQuery : IRequest<GetVisitorByIdDto>

{
    public int Id { get; set; }

    class GetVisitorByIdQueryHandler : IRequestHandler<GetVisitorByIdQuery, GetVisitorByIdDto>
    {
        private readonly IVisitorRepository _visitorRepository;
        private readonly IMapper _mapper;
        public GetVisitorByIdQueryHandler(IVisitorRepository visitorRepository, IMapper mapper)
        {
            _visitorRepository = visitorRepository;
            _mapper = mapper;
        }

        public async Task<GetVisitorByIdDto> Handle(GetVisitorByIdQuery request, CancellationToken cancellationToken)
        {
            var visitor = await _visitorRepository.GetByIdAsync(request.Id);
            if (visitor == null || visitor.IsDeleted)
            {
                throw new NotFoundException($"Visitor with Id {request.Id} not found.");
            }

            return _mapper.Map<GetVisitorByIdDto>(visitor);
        }
    }
}
