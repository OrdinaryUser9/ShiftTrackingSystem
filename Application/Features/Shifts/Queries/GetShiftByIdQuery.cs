using Application.Exceptions;
using Application.Features.Shifts.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Shifts.Queries;

public class GetShiftByIdQuery : IRequest<GetShiftByIdDto>

{
    public int Id { get; set; }

    class GetShiftByIdQueryHandler : IRequestHandler<GetShiftByIdQuery, GetShiftByIdDto>
    {
        private readonly IShiftRepository _shiftRepository;
        private readonly IMapper _mapper;
        public GetShiftByIdQueryHandler(IShiftRepository shiftRepository, IMapper mapper)
        {
            _shiftRepository = shiftRepository;
            _mapper = mapper;
        }

        public async Task<GetShiftByIdDto> Handle(GetShiftByIdQuery request, CancellationToken cancellationToken)
        {
            var shift = await _shiftRepository.GetByIdAsync(request.Id);
            if (shift == null && !shift.IsDeleted)
            {
                throw new NotFoundException($"Shift with Id {request.Id} not found.");
            }

            return _mapper.Map<GetShiftByIdDto>(shift);
        }
    }
}
