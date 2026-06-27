using Core;
using Domain.Enums;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Users.DTOs;

public class CreateUserResponseDto : IDto
{
    public string FullName { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Email { get; set; }
    public string BadgeCode { get; set; }
}
