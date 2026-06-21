using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Application.Features.Visitors.DTOs;

public class GetVisitorListDto
{
    public IList<GetVisitorByIdDto> Items { get; set; }
}
