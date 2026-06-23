using Application.Features.Shifts.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.Shifts.Queries;

public class GetShiftListQuery : IRequest<GetShiftListDto>
{
    public class GetShiftListQueryHandler : IRequestHandler<GetShiftListQuery, GetShiftListDto>
    {
        private readonly IShiftRepository _shiftRepository;
        private readonly IMapper _mapper;

        public GetShiftListQueryHandler(IShiftRepository shiftRepository, IMapper mapper)
        {
            _shiftRepository = shiftRepository;
            _mapper = mapper;
        }

        public async Task<GetShiftListDto> Handle(GetShiftListQuery request, CancellationToken cancellationToken)
        {
            var shifts = await _shiftRepository.GetAllAsync();

            var mappedShifts = _mapper.Map<IList<GetShiftByIdDto>>(shifts.Where(q => !q.IsDeleted));

            return new GetShiftListDto
            {
                Items = mappedShifts
            };
        }
    }
}