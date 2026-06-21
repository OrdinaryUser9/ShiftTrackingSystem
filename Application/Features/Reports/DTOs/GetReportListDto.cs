using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Application.Features.Reports.DTOs;

public class GetReportListDto
{
    public IList<GetReportByIdDto> Items { get; set; }
}
