using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Application.Features.Handovers.DTOs;

public class GetHandoverListDto
{
    public IList<GetHandoverByIdDto> Items { get; set; }
}
