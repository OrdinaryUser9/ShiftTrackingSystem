using Core;
using Domain.Enums;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Permissions.DTOs;

public class CreatePermissionResponseDto : IDto
{
    public string Type { get; set; }
}
