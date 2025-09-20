using CrudEfResponse.Dtos;
using CrudEfResponse.Services;
using Microsoft.AspNetCore.Mvc;

namespace CrudEfResponse.Controllers;
[ApiController]
[Route("[controller]")]
public class UserController(IUserService user):Controller
{
    [HttpGet("get-all")]
    public IActionResult GetAll()
    {
        return Ok(user.GetAll());
    }

    [HttpGet("get-by-id")]
    public IActionResult GetById(int id)
    {
        return Ok(user.GetById(id));
    }

    [HttpPost("Add-User")]
    [Consumes("multipart/form-data")]
    public IActionResult AddBook([FromForm] UserCreateDto users)
    {
        return Ok(user.Add(users));
    }

    [HttpPost("Update-Book")]
    [Consumes("multipart/form-data")]
    public IActionResult UpdateBook([FromForm] UserCreateDto users)
    {
        return Ok(user.Update(users));
    }

    [HttpDelete("DeleteBook")]
    public IActionResult DeleteBook(int id)
    {
        return Ok(user.Delete(id));
    }
}