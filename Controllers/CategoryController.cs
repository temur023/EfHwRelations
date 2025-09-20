using CrudEfResponse.Dtos;
using CrudEfResponse.Services;
using Microsoft.AspNetCore.Mvc;

namespace CrudEfResponse.Controllers;
[ApiController]
[Route("[controller]")]
public class CategoryController(ICategoryService category):Controller
{
    [HttpGet("get-all")]
    public IActionResult GetAll()
    {
        return Ok(category.GetAll());
    }

    [HttpGet("get-by-id")]
    public IActionResult GetById(int id)
    {
        return Ok(category.GetById(id));
    }

    [HttpPost("Add-category")]
    public IActionResult AddBook([FromBody] CategoryCreateDto categories)
    {
        return Ok(category.Add(categories));
    }

    [HttpPost("Update-Category")]
    public IActionResult UpdateBook([FromBody] CategoryCreateDto categories)
    {
        return Ok(category.Update(categories));
    }

    [HttpDelete("DeleteCategory")]
    public IActionResult DeleteBook(int id)
    {
        return Ok(category.Delete(id));
    }
}