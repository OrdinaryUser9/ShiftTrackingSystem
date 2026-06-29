using Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Authentication.DTOs;

public class UserLoginResponseDto : IDto
{
    public string FullName { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public bool? IsAuthorized { get; set; } = false;
}
