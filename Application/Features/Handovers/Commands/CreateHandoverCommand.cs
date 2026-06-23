using Application.Features.Handovers.DTOs;
using Application.Repositories;
using AutoMapper;
using HandoverTrackingSystem.Models;
using MediatR;

namespace Application.Features.Handovers.Commands;

public class CreateHandoverCommand : IRequest<CreateHandoverResponseDto>
{
    public Handover Handover { get; set; }

    class CreateHandoverCommandHandler : IRequestHandler<CreateHandoverCommand, CreateHandoverResponseDto>
    {
        private readonly IHandoverRepository _handoverRepository;
        private readonly IMapper _mapper;
        public CreateHandoverCommandHandler(IHandoverRepository handoverRepository, IMapper mapper)
        {
            _handoverRepository = handoverRepository;
            _mapper = mapper;
        }
        public async Task<CreateHandoverResponseDto> Handle(CreateHandoverCommand request, CancellationToken cancellationToken)
        {
            var Handover = request.Handover;
            if (Handover == null)
            {
                throw new ArgumentNullException(nameof(Handover), "Handover cannot be null.");
            }
            await _handoverRepository.AddAsync(Handover);
            return _mapper.Map<CreateHandoverResponseDto>(Handover);
        }
    }
}
