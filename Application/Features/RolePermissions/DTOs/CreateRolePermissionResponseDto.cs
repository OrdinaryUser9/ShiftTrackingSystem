using Core;
using Domain.Enums;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.DTOs;

public class CreateRolePermissionResponseDto : IDto
{
    public int RoleId { get; set; }
    public int PermissionId { get; set; }
}
