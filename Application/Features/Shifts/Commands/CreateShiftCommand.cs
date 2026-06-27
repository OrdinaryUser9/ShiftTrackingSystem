using Application.Features.Shifts.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;
using ShiftTrackingSystem.Models;

namespace Application.Features.Shifts.Commands;

public class CreateShiftCommand : IRequest<CreateShiftResponseDto>
{
    public Shift Shift { get; set; }

    class CreateShiftCommandHandler : IRequestHandler<CreateShiftCommand, CreateShiftResponseDto>
    {
        private readonly IShiftRepository _shiftRepository;
        private readonly IMapper _mapper;
        public CreateShiftCommandHandler(IShiftRepository shiftRepository, IMapper mapper)
        {
            _shiftRepository = shiftRepository;
            _mapper = mapper;
        }
        public async Task<CreateShiftResponseDto> Handle(CreateShiftCommand request, CancellationToken cancellationToken)
        {
            var shift = request.Shift;
            if (shift == null)
            {
                throw new ArgumentNullException(nameof(shift), "Shift cannot be null.");
            }
            await _shiftRepository.AddAsync(shift);
            return _mapper.Map<CreateShiftResponseDto>(shift);
        }
    }
}
