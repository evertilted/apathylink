using ApathyLink.Modules.Users.Contracts;
using ApathyLink.Modules.Users.DTO;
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
        public async Task<IActionResult> GetByID(Guid id)
        {
            UserInfoDTO? user = await _userService.GetByID(id);
            return user is null
                ? NotFound()
                : Ok(user);
        }

        /// <summary>
        /// Creates a user
        /// </summary>
        /// <param name="userData">Data to create a user from</param>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserCreateDTO userData)
        {
            Guid id = await _userService.Create(userData);
            return CreatedAtAction(nameof(GetByID), new { id }, id);
        }

        /// <summary>
        /// Update an existing user
        /// </summary>
        /// <param name="id">User's ID</param>
        /// <param name="userData">New data</param>
        [HttpPatch("{id:Guid}")]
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
        public async Task<IActionResult> Delete(Guid id)
        {
            bool result = await _userService.Delete(id);
            return result
                ? NoContent()
                : NotFound();
        }
    }
}
