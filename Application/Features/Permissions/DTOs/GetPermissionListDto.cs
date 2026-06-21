using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Application.Features.Permissions.DTOs;

public class GetPermissionListDto
{
    public IList<GetPermissionByIdDto> Items { get; set; }
}
