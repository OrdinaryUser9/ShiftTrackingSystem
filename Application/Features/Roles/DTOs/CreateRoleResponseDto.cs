using Core;
using Domain.Enums;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Roles.DTOs;

public class CreateRoleResponseDto : IDto
{
    public string Name { get; set; }
    public string? Description { get; set; }
}
