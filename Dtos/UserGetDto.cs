using CrudEfResponse.Data.Entities;

namespace CrudEfResponse.Dtos;

public class UserGetDto
{
    public int UserId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime JoinedAt { get; set; }
    public string ProfilePhoto { get; set; }
    
    public UserGetDto(){}

    public UserGetDto(User user)
    {
        UserId = user.UserId;
        Email = user.Email;
        FullName = user.FullName;
        JoinedAt = user.JoinedAt;
        PhoneNumber = user.PhoneNumber;
        ProfilePhoto = Path.Combine("https://localhost:5217", "profilephotos", user.ProfilePhoto);
    }
}