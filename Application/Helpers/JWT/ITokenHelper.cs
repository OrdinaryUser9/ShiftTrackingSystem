using HandoverTrackingSystem.Models;
using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Helpers.JWT
{
    internal interface ITokenHelper
    {
        AccessToken CreateToken(User user);
        //RefreshToken
    }
}
