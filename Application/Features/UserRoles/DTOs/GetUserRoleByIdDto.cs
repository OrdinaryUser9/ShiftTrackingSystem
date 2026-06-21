using Core;
using Domain.Enums;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.UserRoles.DTOs;

public class GetUserRoleByIdDto : IDto
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
}
