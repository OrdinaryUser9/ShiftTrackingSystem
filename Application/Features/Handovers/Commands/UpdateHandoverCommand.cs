using Application.Features.Handovers.DTOs;
using Application.Features.Reports.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.Handovers.Commands;

public class UpdateHandoverCommand : IRequest<UpdateHandoverResponseDto>
{
    public int Id { get; set; }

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
            {
                throw new ArgumentNullException(nameof(handover), "Handover cannot be null.");
            }
            await _handoverRepository.UpdateAsync(handover);
            return _mapper.Map<UpdateHandoverResponseDto>(handover);
        }
    }
}
