using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Application.Features.RolePermissions.DTOs;

public class GetRolePermissionListDto
{
    public IList<GetRolePermissionByIdDto> Items { get; set; }
}
