using Application.Features.Handovers.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.Handovers.Queries;

public class GetHandoverListQuery : IRequest<GetHandoverListDto>
{
    public class GetHandoverListQueryHandler : IRequestHandler<GetHandoverListQuery, GetHandoverListDto>
    {
        private readonly IHandoverRepository _handoverRepository;
        private readonly IMapper _mapper;

        public GetHandoverListQueryHandler(IHandoverRepository handoverRepository, IMapper mapper)
        {
            _handoverRepository = handoverRepository;
            _mapper = mapper;
        }

        public async Task<GetHandoverListDto> Handle(GetHandoverListQuery request, CancellationToken cancellationToken)
        {
            var handovers = await _handoverRepository.GetAllAsync();

            var mappedHandovers = _mapper.Map<IList<GetHandoverByIdDto>>(handovers.Where(q => !q.IsDeleted));

            return new GetHandoverListDto
            {
                Items = mappedHandovers
            };
        }
    }
}