using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Application.Features.Shifts.DTOs;

public class GetShiftListDto
{
    public IList<GetShiftByIdDto> Items { get; set; }
}
