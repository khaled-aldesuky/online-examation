using System;
using System.Collections.Generic;

namespace online_exam.Models;

public partial class Answer
{
    public int AnswerId { get; set; }

    public int? AttemptId { get; set; }

    public int? QuestionId { get; set; }

    public int? SelectedOptionId { get; set; }

    public bool? IsCorrect { get; set; }

    public virtual UserExamAttempt? Attempt { get; set; }

    public virtual Question? Question { get; set; }

    public virtual Option? SelectedOption { get; set; }
}
