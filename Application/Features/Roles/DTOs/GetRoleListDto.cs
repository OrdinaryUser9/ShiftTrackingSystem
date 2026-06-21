using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Application.Features.Roles.DTOs;

public class GetRoleListDto
{
    public IList<GetRoleByIdDto> Items { get; set; }
}
