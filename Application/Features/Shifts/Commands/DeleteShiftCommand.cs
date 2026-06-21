using Application.Exceptions;
using Application.Features.Shifts.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Shifts.Commands;

public class DeleteShiftCommand : IRequest<DeleteShiftResponseDto>
{
    public int Id { get; set; }

    class DeleteShiftCommandHandler : IRequestHandler<DeleteShiftCommand, DeleteShiftResponseDto>
    {
        private readonly IShiftRepository _shiftRepository;
        private readonly IMapper _mapper;
        public DeleteShiftCommandHandler(IShiftRepository shiftRepository, IMapper mapper)
        {
            _shiftRepository = shiftRepository;
            _mapper = mapper;
        }
        public async Task<DeleteShiftResponseDto> Handle(DeleteShiftCommand request, CancellationToken cancellationToken)
        {
            var shift = await _shiftRepository.GetByIdAsync(request.Id);
            if (shift == null)
            {
                throw new NotFoundException("Couldn't find it, sorry");
            }
            await _shiftRepository.DeleteAsync(shift);
            return _mapper.Map<DeleteShiftResponseDto>(shift);
        }
    }
}
