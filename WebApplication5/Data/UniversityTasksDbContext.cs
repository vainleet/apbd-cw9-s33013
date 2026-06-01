using Microsoft.EntityFrameworkCore;
using WebApplication5.Models;

namespace WebApplication5.Data;

public partial class UniversityTasksDbContext : DbContext
{
    public UniversityTasksDbContext(DbContextOptions<UniversityTasksDbContext> options) : base(options)
    {
    }

    public virtual DbSet<Student> Students { get; set; }
    public virtual DbSet<Course> Courses { get; set; }
    public virtual DbSet<Enrollment> Enrollments { get; set; }
    public virtual DbSet<Assignment> Assignments { get; set; }
    public virtual DbSet<Submission> Submissions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId);
            entity.HasIndex(e => e.IndexNumber).IsUnique().HasDatabaseName("UQ_Students_IndexNumber");
            entity.HasIndex(e => e.Email).IsUnique().HasDatabaseName("UQ_Students_Email");
            entity.Property(e => e.IndexNumber).HasMaxLength(20);
            entity.Property(e => e.FirstName).HasMaxLength(80);
            entity.Property(e => e.LastName).HasMaxLength(80);
            entity.Property(e => e.Email).HasMaxLength(160);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseId);
            entity.HasIndex(e => e.Code).IsUnique().HasDatabaseName("UQ_Courses_Code");
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Name).HasMaxLength(160);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(e => e.EnrollmentId);
            entity.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique().HasDatabaseName("UQ_Enrollments_Student_Course");
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .HasConstraintName("FK_Enrollments_Students");
            entity.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .HasConstraintName("FK_Enrollments_Courses");
        });

        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId);
            entity.Property(e => e.Title).HasMaxLength(160);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.DueDate).HasColumnType("datetime2");
            entity.Property(e => e.IsPublished).HasDefaultValue(false);
            entity.HasOne(e => e.Course)
                .WithMany(c => c.Assignments)
                .HasForeignKey(e => e.CourseId)
                .HasConstraintName("FK_Assignments_Courses");
        });

        modelBuilder.Entity<Submission>(entity =>
        {
            entity.HasKey(e => e.SubmissionId);
            entity.HasIndex(e => new { e.AssignmentId, e.StudentId }).IsUnique().HasDatabaseName("UQ_Submissions_Assignment_Student");
            entity.Property(e => e.RepositoryUrl).HasMaxLength(300);
            entity.Property(e => e.SubmittedAt).HasColumnType("datetime2");
            entity.Property(e => e.Feedback).HasMaxLength(1000);
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.HasOne(e => e.Assignment)
                .WithMany(a => a.Submissions)
                .HasForeignKey(e => e.AssignmentId)
                .HasConstraintName("FK_Submissions_Assignments");
            entity.HasOne(e => e.Student)
                .WithMany(s => s.Submissions)
                .HasForeignKey(e => e.StudentId)
                .HasConstraintName("FK_Submissions_Students");
        });
    }
}
