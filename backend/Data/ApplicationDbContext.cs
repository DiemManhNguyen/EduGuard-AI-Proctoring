using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Models;

namespace ProctoringApp.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<ExamSession> ExamSessions { get; set; }
        public DbSet<CheatingLog> CheatingLogs { get; set; }
        public DbSet<ExamEnrollment> ExamEnrollments { get; set; }
        public DbSet<StudentAnswer> StudentAnswers { get; set; }
        public DbSet<ExamWhitelist> ExamWhitelists { get; set; }
        public DbSet<CourseClass> CourseClasses { get; set; }
        public DbSet<CourseClassMember> CourseClassMembers { get; set; }
        public DbSet<QuestionBankItem> QuestionBankItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Exam>()
                .HasOne(e => e.CreatedBy)
                .WithMany()
                .HasForeignKey(e => e.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);
                
            modelBuilder.Entity<Question>()
                .HasOne(q => q.Exam)
                .WithMany(e => e.Questions)
                .HasForeignKey(q => q.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ExamSession>()
                .HasOne(es => es.Exam)
                .WithMany()
                .HasForeignKey(es => es.ExamId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExamSession>()
                .HasOne(es => es.User)
                .WithMany()
                .HasForeignKey(es => es.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CheatingLog>()
                .HasOne(cl => cl.ExamSession)
                .WithMany(es => es.CheatingLogs)
                .HasForeignKey(cl => cl.ExamSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ExamEnrollment>()
                .HasOne(ee => ee.User)
                .WithMany()
                .HasForeignKey(ee => ee.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ExamEnrollment>()
                .HasOne(ee => ee.Exam)
                .WithMany(e => e.Enrollments)
                .HasForeignKey(ee => ee.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ExamWhitelist>()
                .HasOne(ew => ew.Exam)
                .WithMany(e => e.Whitelists)
                .HasForeignKey(ew => ew.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CourseClass>()
                .HasOne(cc => cc.Teacher)
                .WithMany()
                .HasForeignKey(cc => cc.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CourseClassMember>()
                .HasOne(cm => cm.CourseClass)
                .WithMany(cc => cc.Members)
                .HasForeignKey(cm => cm.CourseClassId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CourseClassMember>()
                .HasOne(cm => cm.User)
                .WithMany()
                .HasForeignKey(cm => cm.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Exam>()
                .HasOne(e => e.CourseClass)
                .WithMany(cc => cc.Exams)
                .HasForeignKey(e => e.CourseClassId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<QuestionBankItem>()
                .HasOne(q => q.CreatedBy)
                .WithMany()
                .HasForeignKey(q => q.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
