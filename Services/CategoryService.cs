using CrudEfResponse.Data;
using CrudEfResponse.Dtos;
using Microsoft.EntityFrameworkCore;

namespace CrudEfResponse.Services;

public class CategoryService(DataContext context):ICategoryService
{
    public List<CategoryGetDto> GetAll()
    {
        var categories = context.Categories.Include(c=>c.Books).Select(c => new CategoryGetDto(c)).ToList();
        return categories;
    }

    public CategoryGetDto GetById(int id)
    {
        var exist = context.Categories.Include(c=>c.Books).FirstOrDefault(c=>c.Id == id);
        if (exist == null) throw new Exception("No category found!");
        return new CategoryGetDto(exist);
    }

    public CategoryGetDto Add(CategoryCreateDto category)
    {
        var entity = category.ConvertToCategory();
        context.Categories.Add(entity);
        context.SaveChanges();
        return new CategoryGetDto(entity);
    }

    public CategoryGetDto Update(CategoryCreateDto category)
    {
        var exist = context.Categories.Include(c=>c.Books).FirstOrDefault(c=>c.Id== category.Id);
        if (exist == null) throw new Exception("No category found!");
        exist.CategoryName = category.CategoryName;
        context.SaveChanges();
        return new CategoryGetDto(exist);
    }

    public bool Delete(int id)
    {
        var exist = context.Categories.Find(id);
        if (exist == null) throw new Exception("No category found!");
        context.Categories.Remove(exist);
        context.SaveChanges();
        return true;
    }
}