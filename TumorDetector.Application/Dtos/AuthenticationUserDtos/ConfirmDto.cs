using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TumorDetector.Application.Dtos.AuthenticationUserDtos
{
    public class ConfirmDto
    {
        [Required]
        public string userId { get; set; }

        [Required]
        public string code { get; set; }
    }
}
