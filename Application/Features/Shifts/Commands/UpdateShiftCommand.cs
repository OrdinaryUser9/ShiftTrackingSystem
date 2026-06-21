using Application.Features.Shifts.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Shifts.Commands;

public class UpdateShiftCommand : IRequest<UpdateShiftResponseDto>
{
    public int Id { get; set; }

    class UpdateShiftCommandHandler : IRequestHandler<UpdateShiftCommand, UpdateShiftResponseDto>
    {
        private readonly IShiftRepository _shiftRepository;
        private readonly IMapper _mapper;
        public UpdateShiftCommandHandler(IShiftRepository shiftRepository, IMapper mapper)
        {
            _shiftRepository = shiftRepository;
            _mapper = mapper;
        }

        public async Task<UpdateShiftResponseDto> Handle(UpdateShiftCommand request, CancellationToken cancellationToken)
        {
            var shift = await _shiftRepository.GetByIdAsync(request.Id);
            if (shift == null)
            {
                throw new ArgumentNullException(nameof(shift), "Shift cannot be null.");
            }
            await _shiftRepository.UpdateAsync(shift);
            return _mapper.Map<UpdateShiftResponseDto>(shift);
        }
    }
}
