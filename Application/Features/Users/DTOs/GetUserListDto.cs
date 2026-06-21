using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Application.Features.Users.DTOs;

public class GetUserListDto
{
    public IList<GetUserByIdDto> Items { get; set; }
}
