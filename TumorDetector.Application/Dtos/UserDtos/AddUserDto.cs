using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TumorDetector.Application.Dtos.UserDtos
{
    public class AddUserDto
    {
        [Required(ErrorMessage = "the username is required")]
        [StringLength(50, ErrorMessage = "the user name couldn't be more than 50 letters")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "the first name is required")]
        [StringLength(100, ErrorMessage = "the first name couldn't be more than 50 letters")]
        public string firstName { get; set; }
        [Required(ErrorMessage = "the last name is required")]
        [StringLength(100, ErrorMessage = "the last name couldn't be more than 50 letters")]
        public string lastName { get; set; }
        [Required(ErrorMessage = "the email address required")]
        [EmailAddress(ErrorMessage = "this is invalid Email")]
        public string Email { get; set; }
        [StringLength(50, MinimumLength = 6, ErrorMessage = "the password must be between 6 and 50 letters")]
        [DataType(DataType.Password)] //عشان تظهر ال password ***
        [Required(ErrorMessage = "the password is required")]
        public string Password { get; set; }
        [Required]
        [Phone(ErrorMessage = "the phone number is invalid")]
        public string MobileNumber { get; set; }
        [Required(ErrorMessage = "the birth date is required")]
        [DataType(DataType.Date, ErrorMessage = "the date is invalid")]
        public DateOnly DateOfBirth { get; set; }
        public IFormFile? ProfileImage { get; set; }
        public List<RolesOFUserDto> Roles { get; set; }
    }
}
