using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>GET: Retrieve a list of all users.</summary>
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetUsers()
    {
        var users = _userService.GetAll();
        return Ok(users);
    }

    /// <summary>GET: Retrieve a specific user by ID.</summary>
    [HttpGet("{id:int}")]
    public ActionResult<User> GetUser(int id)
    {
        var user = _userService.GetById(id);
        if (user == null)
            return NotFound(new { error = "User not found.", id });
        return Ok(user);
    }

    /// <summary>POST: Add a new user.</summary>
    [HttpPost]
    public ActionResult<User> CreateUser([FromBody] CreateUserRequest request)
    {
        if (request == null)
            return BadRequest(new { error = "Request body is required." });

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var firstName = request.FirstName.Trim();
        var lastName = request.LastName.Trim();
        var department = request.Department.Trim();
        if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(department))
            return BadRequest(new { error = "FirstName, LastName, and Department cannot be empty or whitespace." });

        var user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = request.Email.Trim().ToLowerInvariant(),
            Department = department
        };

        var created = _userService.Add(user);
        return CreatedAtAction(nameof(GetUser), new { id = created.Id }, created);
    }

    /// <summary>PUT: Update an existing user's details.</summary>
    [HttpPut("{id:int}")]
    public ActionResult<User> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        if (request == null)
            return BadRequest(new { error = "Request body is required." });

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var firstName = request.FirstName.Trim();
        var lastName = request.LastName.Trim();
        var department = request.Department.Trim();
        if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(department))
            return BadRequest(new { error = "FirstName, LastName, and Department cannot be empty or whitespace." });

        var user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = request.Email.Trim().ToLowerInvariant(),
            Department = department
        };

        var updated = _userService.Update(id, user);
        if (updated == null)
            return NotFound(new { error = "User not found.", id });
        return Ok(updated);
    }

    /// <summary>DELETE: Remove a user by ID.</summary>
    [HttpDelete("{id:int}")]
    public ActionResult DeleteUser(int id)
    {
        if (!_userService.Delete(id))
            return NotFound(new { error = "User not found.", id });
        return NoContent();
    }
}
