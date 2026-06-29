using Application.Features.Handovers.DTOs;
using Application.Features.Visitors.DTOs;
using Core;
using Domain.Enums;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Reports.DTOs;

public class GetReportByIdDto : IDto
{
    public DateTime ReportDate { get; set; }

    public int CreatorId { get; set; }

    public string Note { get; set; }

    public ReportStatus Status { get; set; }

    public int ShiftId { get; set; }

    // Added this later on
    public IList<GetVisitorByIdDto> Visitors { get; set; } = [];

    // Added this very later on
    public GetHandoverByIdDto Handover { get; set; }
}
