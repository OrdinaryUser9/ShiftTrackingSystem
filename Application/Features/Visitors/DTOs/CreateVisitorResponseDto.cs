using Core;
using Domain.Enums;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Visitors.DTOs;

public class CreateVisitorResponseDto : IDto
{
    public string FullName { get; set; }

    public string DocumentName { get; set; }

    //public int? EmployeeId { get; set; }
    public VisitorType VisitorType { get; set; }

    public DateTime EntryTime { get; set; }
    public DateTime LeaveTime { get; set; }

    public int ReportId { get; set; }
}
