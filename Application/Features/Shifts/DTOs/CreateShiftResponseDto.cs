using Core;
using Domain.Enums;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Shifts.DTOs;

public class CreateShiftResponseDto : IDto
{
    public string Name { get; set; }

    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}
