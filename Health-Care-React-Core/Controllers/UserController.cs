using Health_Care_React_Core.Models;
using Health_Care_React_Core.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    // GET: api/user
    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetAll()
    {
        var user = await _userService.GetAllUsersAsync();
        return Ok(user);
    }

    // GET: api/user/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    // POST: api/user
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] User user)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _userService.AddUserAsync(user);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    // PUT: api/user/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] User updatedUser)
    {
        if (id != updatedUser.Id)
            return BadRequest("ID mismatch");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = await _userService.GetUserByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _userService.UpdateUserAsync(updatedUser);
        return NoContent();
    }

    // DELETE: api/user/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var existing = await _userService.GetUserByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _userService.DeleteUserAsync(id);
        return NoContent();
    }
}
