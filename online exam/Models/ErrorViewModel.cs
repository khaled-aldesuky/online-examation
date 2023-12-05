using online_exam.Models;
using System.Security.Permissions;

namespace online_exam.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
        public int UserId { get; set; }
        
        public string FirstName { get; set; }
      
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
     
        public string Email { get; set; }

        
        public string Password { get; set; }


        public string RepeatPassword { get; set; }

       
        public string UserType { get; set; }

        public virtual ICollection<UserExamAttempt> UserExamAttempts { get; set; } = new List<UserExamAttempt>();
    }
}
