using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace online_exam.Models;

public partial class UserExamAttempt
{
    [Key]
    public int AttemptId { get; set; }

 //   public int? UserId { get; set; }

   // public int? ExamId { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public int? Score { get; set; }

    public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();

    public virtual Exam? Exam { get; set; }

    public virtual User? User { get; set; }
}
