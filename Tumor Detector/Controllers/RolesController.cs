using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TumorDetector.Application.Dtos.AccountDtos;

namespace Tumor_Detector.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
    private readonly RoleManager<IdentityRole> _roleManager;


        public RolesController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            var roles = _roleManager.Roles.Select(r => r.Name).ToList();
            return Ok(roles);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>AddRole(AddRoleDto model)
        {
            if (ModelState.IsValid)
            {
                var roleExisted = await _roleManager.RoleExistsAsync(model.Name);
                if (roleExisted)
                {
                    ModelState.AddModelError("Name", "this role is already exists");
                }
                await _roleManager.CreateAsync(new IdentityRole(model.Name.Trim()));
                return Ok("created");
            }
            return BadRequest(ModelState);
        }

    }
}
