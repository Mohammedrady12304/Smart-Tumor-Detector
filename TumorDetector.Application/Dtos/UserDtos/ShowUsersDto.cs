using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TumorDetector.Application.Dtos.UserDtos
{
    public class ShowUsersDto
    {
        public string id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string userName { get; set; }
        public string Email { get; set; }
        public IEnumerable<string> Roles { get; set; }


    }
}
