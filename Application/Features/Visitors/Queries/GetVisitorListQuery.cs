using Application.Features.Visitors.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.Visitors.Queries;

public class GetVisitorListQuery : IRequest<GetVisitorListDto>
{
    public class GetVisitorListQueryHandler : IRequestHandler<GetVisitorListQuery, GetVisitorListDto>
    {
        private readonly IVisitorRepository _visitorRepository;
        private readonly IMapper _mapper;

        public GetVisitorListQueryHandler(IVisitorRepository visitorRepository, IMapper mapper)
        {
            _visitorRepository = visitorRepository;
            _mapper = mapper;
        }

        public async Task<GetVisitorListDto> Handle(GetVisitorListQuery request, CancellationToken cancellationToken)
        {
            var visitors = await _visitorRepository.GetAllAsync();

            var mappedVisitors = _mapper.Map<IList<GetVisitorByIdDto>>(visitors.Where(q => !q.IsDeleted));

            return new GetVisitorListDto
            {
                Items = mappedVisitors
            };
        }
    }
}