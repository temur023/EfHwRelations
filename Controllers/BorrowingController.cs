using CrudEfResponse.Dtos;
using CrudEfResponse.Services;
using Microsoft.AspNetCore.Mvc;

namespace CrudEfResponse.Controllers;
[ApiController]
[Route("[controller]")]
public class BorrowingController(IBorrowingService borrowing):Controller
{
    [HttpGet("get-all")]
    public IActionResult GetAll()
    {
        return Ok(borrowing.GetAll());
    }

    [HttpGet("get-by-id")]
    public IActionResult GetById(int id)
    {
        return Ok(borrowing.GetById(id));
    }

    [HttpPost("Add-Borrowing")]
    public IActionResult AddBook([FromBody] BorrowingCreateDto borrowings)
    {
        return Ok(borrowing.Add(borrowings));
    }

    [HttpPost("Update-Borrowing")]
    public IActionResult UpdateBook([FromBody] BorrowingCreateDto borrowings)
    {
        return Ok(borrowing.Update(borrowings));
    }

    [HttpDelete("DeleteBorrowing")]
    public IActionResult DeleteBook(int id)
    {
        return Ok(borrowing.Delete(id));
    }
}