using online_exam.Models;
using Microsoft.EntityFrameworkCore;



namespace online_exam.Data
{
    public class OnlineDbContext:DbContext
    {
        public OnlineDbContext() { }
        public OnlineDbContext(DbContextOptions<OnlineDbContext> options) : base(options)
        { }
        //حلقه الوصل بين ال mvc , db
        public DbSet<Answer> Answer { get; set; }
        public DbSet<Course> Course { get; set; }
        public DbSet<Exam> Exam { get; set; }
        public DbSet<Option> Option { get; set; }
        public DbSet<Question> Question { get; set; }
        public DbSet<UserExamAttempt> UserExamAttempt { get; set; }
        public DbSet<User> User { get; set; }
    }
}
