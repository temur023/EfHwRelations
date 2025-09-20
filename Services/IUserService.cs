using CrudEfResponse.Dtos;

namespace CrudEfResponse.Services;

public interface IUserService
{
    List<UserGetDto> GetAll();
    UserGetDto GetById(int id);
    UserGetDto Add(UserCreateDto user);
    UserGetDto Update(UserCreateDto user);
    bool Delete(int id);
}