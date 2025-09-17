using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TumorDetector.Application.Dtos.UserDtos
{
    public class UserRolesDto
    {
        public string id { get; set; }
        public string username { get; set; }
        public List<RolesOFUserDto> Roles { get; set; }
    }
}
