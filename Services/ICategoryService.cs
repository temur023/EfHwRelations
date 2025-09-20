using CrudEfResponse.Dtos;

namespace CrudEfResponse.Services;

public interface ICategoryService
{
    List<CategoryGetDto> GetAll();
    CategoryGetDto GetById(int id);
    CategoryGetDto Add(CategoryCreateDto category);
    CategoryGetDto Update(CategoryCreateDto category);
    bool Delete(int id);
}