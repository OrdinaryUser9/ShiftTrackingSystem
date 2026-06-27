using Application.Exceptions;
using Application.Features.Handovers.DTOs;
using Application.Repositories;
using AutoMapper;
using Domain.Enums;
using MediatR;

public class UpdateHandoverCommand : IRequest<UpdateHandoverResponseDto>
{
    public int Id { get; set; }
    public string AcceptorNote { get; set; }
    public HandoverStatus Status { get; set; }

    class UpdateHandoverCommandHandler : IRequestHandler<UpdateHandoverCommand, UpdateHandoverResponseDto>
    {
        private readonly IHandoverRepository _handoverRepository;
        private readonly IMapper _mapper;

        public UpdateHandoverCommandHandler(IHandoverRepository handoverRepository, IMapper mapper)
        {
            _handoverRepository = handoverRepository;
            _mapper = mapper;
        }

        public async Task<UpdateHandoverResponseDto> Handle(UpdateHandoverCommand request, CancellationToken cancellationToken)
        {
            var handover = await _handoverRepository.GetByIdAsync(request.Id);
            if (handover == null)
                throw new NotFoundException("Handover not found.");

            handover.AcceptorNote = request.AcceptorNote;
            handover.Status = request.Status;

            await _handoverRepository.UpdateAsync(handover);
            return _mapper.Map<UpdateHandoverResponseDto>(handover);
        }
    }
}