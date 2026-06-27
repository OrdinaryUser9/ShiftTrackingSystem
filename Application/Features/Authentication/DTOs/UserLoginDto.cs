using Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Authentication.DTOs;

public class UserLoginDto : IDto
{
    public string Email { get; set; }
    public string Password { get; set; }
    public bool? IsAuthorized { get; set; } = false;
}
