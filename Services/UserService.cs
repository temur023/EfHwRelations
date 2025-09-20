using CrudEfResponse.Data;
using CrudEfResponse.Dtos;

namespace CrudEfResponse.Services;

public class UserService(DataContext context):IUserService
{
    public List<UserGetDto> GetAll()
    {
        var users = context.Users.Select(u => new UserGetDto(u)).ToList();
        return users;
    }

    public UserGetDto GetById(int id)
    {
        var exist = context.Users.Find(id);
        if (exist == null) throw new Exception("No Borrowing Found!");
        return new UserGetDto(exist);
    }

    public UserGetDto Add(UserCreateDto user)
    {
        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(user.ProfilePhoto.FileName);
        var filePath = Path.Combine("wwwroot/profilephotos", fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            user.ProfilePhoto.CopyTo(stream);
        }
        var entity = user.ConvertToUser();
        entity.ProfilePhoto = "/profilephotos/" + fileName;
        context.Users.Add(entity);
        context.SaveChanges();
        return new UserGetDto()
        {
            UserId = entity.UserId,
            Email = user.Email,
            FullName = user.FullName,
            JoinedAt = user.JoinedAt,
            PhoneNumber = user.PhoneNumber,
            ProfilePhoto = user.ProfilePhoto.Name
        };
    }

    public UserGetDto Update(UserCreateDto user)
    {
        var existing = context.Users.Find(user.UserId);
        if (existing == null) throw new Exception("No User Found!");
        if (user.ProfilePhoto != null)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(user.ProfilePhoto.FileName);
            var filePath = Path.Combine("/wwwroot/profilephotos", fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                user.ProfilePhoto.CopyTo(stream);
            }

            existing.ProfilePhoto = "/profilephotos/" + fileName;
        }
        
        existing.PhoneNumber = user.PhoneNumber;
        existing.Email = user.Email;
        existing.FullName = user.FullName;
        existing.JoinedAt = user.JoinedAt;

        context.SaveChanges();
        return new UserGetDto(existing);
    }

    public bool Delete(int id)
    {
        var exist = context.Users.Find(id);
        if (exist == null) throw new Exception("No Borrowing Found!");
        context.Users.Remove(exist);
        context.SaveChanges();
        return true;
    }
}