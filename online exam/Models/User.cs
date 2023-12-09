using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BCrypt.Net;
namespace online_exam.Models;

public partial class User
{
    public int UserId { get; set; }
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string LastName { get; set; }
    [Required]
    [RegularExpression("^[0-9]+$", ErrorMessage = "Please enter a valid phone number.")]
    public string PhoneNumber { get; set; }
    [Required]
    [RegularExpression(".+\\@.+\\..+", ErrorMessage = "Please Enter Valid E-mail")]
    public string Email { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Please Minimum password is 8 and Maxmum is 100 leter")]
    public string Password { get; set; }
    
    [Required]
    public string RepeatPassword { get; set; }
    
    [Required]
    public string UserType { get; set; }

    [Required(ErrorMessage = "Please choose the Profile Photo")]
    [Display(Name = "Profile Photo")]
    [NotMapped]
    public string Photo { get; set; }

    public virtual ICollection<UserExamAttempt> UserExamAttempts { get; set; } = new List<UserExamAttempt>();
}
