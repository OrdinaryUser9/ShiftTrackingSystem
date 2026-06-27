using Core;
using Domain.Enums;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Handovers.DTOs;

public class UpdateHandoverResponseDto : IDto
{
    public string AcceptorNote { get; set; }
    public HandoverStatus Status { get; set; }
}
