using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace QueueLess.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        // GET: api/admin/users
        [HttpGet("users")]
        public IActionResult GetAllUsers()
        {
            return Ok("Get all users endpoint");
        }

        // POST: api/admin/staff
        [HttpPost("staff")]
        public IActionResult CreateStaff()
        {
            return Ok("Create staff endpoint");
        }

        // PUT: api/admin/users/{id}/role
        [HttpPut("users/{id}/role")]
        public IActionResult UpdateUserRole(int id)
        {
            return Ok("Update user role endpoint");
        }

        // PUT: api/admin/users/{id}/status
        [HttpPut("users/{id}/status")]
        public IActionResult UpdateUserStatus(int id)
        {
            return Ok("Update user status endpoint");
        }
    }
}
