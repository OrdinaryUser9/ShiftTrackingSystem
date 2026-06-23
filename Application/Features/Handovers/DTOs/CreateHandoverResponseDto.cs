using Core;
using Domain.Enums;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Handovers.DTOs;

public class CreateHandoverResponseDto : IDto
{
    public int ReportId { get; set; }

    public int AcceptorId { get; set; }
    public string AcceptorNote { get; set; }

    public int SenderId { get; set; }
    public string SenderNote { get; set; }

    public HandoverStatus Status { get; set; }
}
