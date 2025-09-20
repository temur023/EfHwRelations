using CrudEfResponse.Dtos;
using CrudEfResponse.Services;
using Microsoft.AspNetCore.Mvc;

namespace CrudEfResponse.Controllers;
[ApiController]
[Route("[controller]")]
public class BookController(IBookService book):Controller
{
    [HttpGet("get-all")]
    public IActionResult GetAll()
    {
        return Ok(book.GetAll());
    }

    [HttpGet("get-by-id")]
    public IActionResult GetById(int id)
    {
        return Ok(book.GetById(id));
    }

    [HttpPost("Add-book")]
    public IActionResult AddBook([FromBody] BookCreateDto books)
    {
        return Ok(book.Add(books));
    }

    [HttpPost("Update-Book")]
    public IActionResult UpdateBook([FromBody] BookCreateDto books)
    {
        return Ok(book.Update(books));
    }

    [HttpDelete("DeleteBook")]
    public IActionResult DeleteBook(int id)
    {
        return Ok(book.Delete(id));
    }
}