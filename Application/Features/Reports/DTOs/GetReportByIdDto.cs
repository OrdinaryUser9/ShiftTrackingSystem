using Application.Features.Handovers.DTOs;
using Application.Features.Visitors.DTOs;
using Core;
using Domain.Enums;

namespace Application.Features.Reports.DTOs;

public class GetReportByIdDto : IDto
{
    public DateTime ReportDate { get; set; }
    public int CreatorId { get; set; }
    public string Note { get; set; }
    public ReportStatus Status { get; set; }
    public int ShiftId { get; set; }
    public IList<GetVisitorByIdDto> Visitors { get; set; } = [];
    public GetHandoverByIdDto Handover { get; set; }
}