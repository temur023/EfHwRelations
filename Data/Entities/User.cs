using System.ComponentModel.DataAnnotations;

namespace CrudEfResponse.Data.Entities;

public class User
{
   [Key] public int UserId { get; set; }
   [MaxLength(50)] public string FullName { get; set; }
   [MaxLength(50)] public string Email { get; set; }
   [MaxLength(10)] public string PhoneNumber { get; set; }
   public DateTime JoinedAt { get; set; }
   public string ProfilePhoto { get; set; }
}