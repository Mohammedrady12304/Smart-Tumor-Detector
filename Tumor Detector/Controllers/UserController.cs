using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.Pkcs;
using TumorDetector.Application.Dtos.UserDtos;
using TumorDetector.Application.IServices;
using TumorDetector.Application.Services;
using TumorDetector.Core.Entities;

namespace Tumor_Detector.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UserController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IAuthService _authService;
        public UserController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IAuthService authService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _authService = authService;
        }

        [HttpGet("ShowAllUsers")]
        public async Task<IActionResult> ShowAllUsers()
        {
            var usersList = await _userManager.Users.ToListAsync();
            var result = new List<ShowUsersDto>();

            foreach (var user in usersList)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new ShowUsersDto
                {
                    id = user.Id,
                    FName = user.FirstName,
                    LName = user.LastName,
                    userName = user.UserName,
                    Email = user.Email,
                    Roles = roles
                });
            }

            if (result.Any())
                return Ok(result);
            return BadRequest("There are no users yet");
        }



        [HttpGet("AddUser")]
        public async Task<IActionResult> AddUser()
        {
            var roles = await _roleManager.Roles.Select(r => new RolesOFUserDto
            {
                id = r.Id,
                Name = r.Name
            }).ToListAsync();

            var addUserDto = new AddUserDto
            {
                Roles=roles

            };
            return Ok(addUserDto);
        }

        [HttpPost("AddUser")]
        public async Task<IActionResult> AddUser(AddUserDto addUserDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!addUserDto.Roles.Any(r => r.IsSlected))
            {
                ModelState.AddModelError("Roles", "you must select at least one role for the user you add");
                return BadRequest(ModelState);
            }
            if (await _userManager.FindByNameAsync(addUserDto.UserName) != null)
            {

                ModelState.AddModelError("UserName", "this username is already exists");
                return BadRequest(ModelState);
            }
            if(await _userManager.FindByEmailAsync(addUserDto.Email) != null)
            {

                ModelState.AddModelError("Email", "this email is already exists");
                return BadRequest(ModelState);
            }
            var user = new ApplicationUser();
            user.UserName = addUserDto.UserName;
            user.Email = addUserDto.Email;
            user.MobilePhone = addUserDto.MobileNumber;
            user.BirthOfDate = addUserDto.DateOfBirth;
          //  user.ProfilePicture = await _authService.ConvertFormFileToByteArrayAsync(addUserDto.ProfileImage);

            var result = await _userManager.CreateAsync(user,addUserDto.Password);
            if (!result.Succeeded)
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("Roles", item.Description);
                }
           await _userManager.AddToRolesAsync(user, addUserDto.Roles.Where(r => r.IsSlected).Select(r => r.Name));
            return Ok("Created");

        }

        [HttpGet("ManageRoles")]
        public async Task<IActionResult> ManageRoles(string UserId)
        {
            var user = await _userManager.FindByIdAsync(UserId);
            if (user == null)
                return NotFound();
            var roles = await _roleManager.Roles.ToListAsync();
            var DtoModel = new UserRolesDto
            {
                id = user.Id,
                username = user.UserName,
                Roles = roles.Select(role => new RolesOFUserDto
                {
                    id = role.Id,
                    Name = role.Name,
                    IsSlected = _userManager.IsInRoleAsync(user, role.Name).Result
                }).ToList()
            };
            return Ok(DtoModel);


        }
        [HttpPost("ManageRoles")]
        public async Task<IActionResult> ManageRoles(UserRolesDto model)
        {
            var user = await _userManager.FindByIdAsync(model.id);
            if (user == null)
                return NotFound();
            var userRoles = await _userManager.GetRolesAsync(user);
            var roles = model.Roles;
            foreach(var role in roles)
            {
                if (role.IsSlected && !userRoles.Any(r => r == role.Name))
                await _userManager.AddToRoleAsync(user, role.Name);
                if (!role.IsSlected && userRoles.Any(r => r == role.Name))
                    await _userManager.RemoveFromRoleAsync(user, role.Name);

            }
            return NoContent();


        }
    }
}
