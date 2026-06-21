using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Application.Features.UserRoles.DTOs;

public class GetUserRoleListDto
{
    public IList<GetUserRoleByIdDto> Items { get; set; }
}
