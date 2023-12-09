using System;
using System.Collections.Generic;

namespace online_exam.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string? CourseName { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
}
