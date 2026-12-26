using ApathyLink.Modules.Users.Contracts;
using ApathyLink.Modules.Users.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApathyLink.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService) => _userService = userService;

        /// <summary>
        /// Get a list of all users
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Get()
        {
            IReadOnlyList<UserInfoDTO> users = await _userService.Get();
            return Ok(users);
        }

        /// <summary>
        /// Get exact user by their ID
        /// </summary>
        /// <param name="id">User's ID</param>
        [HttpGet("{id:Guid}")]
        [Authorize]
        public async Task<IActionResult> GetByID(Guid id)
        {
            UserInfoDTO? user = await _userService.GetById(id);
            return user is null
                ? NotFound()
                : Ok(user);
        }

        /// <summary>
        /// Update an existing user
        /// </summary>
        /// <param name="id">User's ID</param>
        /// <param name="userData">New data</param>
        [HttpPatch("{id:Guid}")]
        [Authorize]
        public async Task<IActionResult> Update(Guid id, [FromBody] UserUpdateDTO userData)
        {
            bool result = await _userService.Update(id, userData);
            return result
                ? NoContent()
                : NotFound();
        }

        /// <summary>
        /// Delete an existing user
        /// </summary>
        /// <param name="id">User's ID</param>
        [HttpDelete("{id:Guid}")]
        [Authorize]
        public async Task<IActionResult> Delete(Guid id)
        {
            bool result = await _userService.Delete(id);
            return result
                ? NoContent()
                : NotFound();
        }
    }
}
