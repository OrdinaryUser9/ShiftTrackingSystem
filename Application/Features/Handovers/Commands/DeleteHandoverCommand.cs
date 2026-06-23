using Application.Exceptions;
using Application.Features.Handovers.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.Handovers.Commands;

public class DeleteHandoverCommand : IRequest<DeleteHandoverResponseDto>
{
    public int Id { get; set; }

    class DeleteHandoverCommandHandler : IRequestHandler<DeleteHandoverCommand, DeleteHandoverResponseDto>
    {
        private readonly IHandoverRepository _handoverRepository;
        private readonly IMapper _mapper;
        public DeleteHandoverCommandHandler(IHandoverRepository handoverRepository, IMapper mapper)
        {
            _handoverRepository = handoverRepository;
            _mapper = mapper;
        }
        public async Task<DeleteHandoverResponseDto> Handle(DeleteHandoverCommand request, CancellationToken cancellationToken)
        {
            var handover = await _handoverRepository.GetByIdAsync(request.Id);
            if (handover == null)
            {
                throw new NotFoundException("Couldn't find it, sorry");
            }
            await _handoverRepository.DeleteAsync(handover);
            return _mapper.Map<DeleteHandoverResponseDto>(handover);
        }
    }
}
