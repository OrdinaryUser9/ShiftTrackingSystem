using Application.Exceptions;
using Application.Features.Handovers.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Handovers.Queries;

public class GetHandoverByIdQuery : IRequest<GetHandoverByIdDto>

{
    public int Id { get; set; }

    class GetHandoverByIdQueryHandler : IRequestHandler<GetHandoverByIdQuery, GetHandoverByIdDto>
    {
        private readonly IHandoverRepository _handoverRepository;
        private readonly IMapper _mapper;
        public GetHandoverByIdQueryHandler(IHandoverRepository handoverRepository, IMapper mapper)
        {
            _handoverRepository = handoverRepository;
            _mapper = mapper;
        }

        public async Task<GetHandoverByIdDto> Handle(GetHandoverByIdQuery request, CancellationToken cancellationToken)
        {
            var handover = await _handoverRepository.GetByIdAsync(request.Id);
            if (handover == null && !handover.IsDeleted)
            {
                throw new NotFoundException($"Handover with Id {request.Id} not found.");
            }

            return _mapper.Map<GetHandoverByIdDto>(handover);
        }
    }
}
