using CrudEfResponse.Data.Entities;

namespace CrudEfResponse.Dtos;

public class UserCreateDto
{
    public int UserId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime JoinedAt { get; set; }
    public IFormFile ProfilePhoto { get; set; }

    public User ConvertToUser()
    {
        return new User()
        {
            UserId = this.UserId,
            Email = this.Email,
            FullName = this.FullName,
            JoinedAt = this.JoinedAt,
            PhoneNumber = this.PhoneNumber,
            ProfilePhoto = ProfilePhoto.Name
        };
    }
}