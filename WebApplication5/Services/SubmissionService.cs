using Microsoft.EntityFrameworkCore;
using WebApplication5.Data;
using WebApplication5.DTOs;
using WebApplication5.Models;

namespace WebApplication5.Services;

public class SubmissionService
{
    private readonly UniversityTasksDbContext _context;

    public SubmissionService(UniversityTasksDbContext context)
    {
        _context = context;
    }

    public async Task<(SubmissionDto? Result, string? Error, int StatusCode)> CreateSubmissionAsync(CreateSubmissionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RepositoryUrl) || !dto.RepositoryUrl.StartsWith("https://"))
            return (null, "RepositoryUrl must be non-empty and start with https://", 400);

        var student = await _context.Students.FindAsync(dto.StudentId);
        if (student == null)
            return (null, "Student not found", 404);
        if (!student.IsActive)
            return (null, "Student is not active", 400);

        var assignment = await _context.Assignments
            .Include(a => a.Course)
            .FirstOrDefaultAsync(a => a.AssignmentId == dto.AssignmentId);
        if (assignment == null)
            return (null, "Assignment not found", 404);
        if (!assignment.IsPublished)
            return (null, "Assignment is not published", 400);

        var isEnrolled = await _context.Enrollments.AnyAsync(e =>
            e.StudentId == dto.StudentId &&
            e.CourseId == assignment.CourseId &&
            (e.Status == "Active" || e.Status == "Completed"));
        if (!isEnrolled)
            return (null, "Student is not enrolled in the course with Active or Completed status", 400);

        var alreadySubmitted = await _context.Submissions.AnyAsync(s =>
            s.StudentId == dto.StudentId && s.AssignmentId == dto.AssignmentId);
        if (alreadySubmitted)
            return (null, "Student has already submitted this assignment", 409);

        var now = DateTime.UtcNow;
        var submission = new Submission
        {
            AssignmentId = dto.AssignmentId,
            StudentId = dto.StudentId,
            RepositoryUrl = dto.RepositoryUrl,
            SubmittedAt = now,
            Status = assignment.IsOverdue(now) ? "Late" : "Submitted"
        };

        _context.Submissions.Add(submission);
        await _context.SaveChangesAsync();

        var result = new SubmissionDto
        {
            SubmissionId = submission.SubmissionId,
            Student = new SubmissionStudentDto
            {
                StudentId = student.StudentId,
                IndexNumber = student.IndexNumber,
                FullName = student.FullName
            },
            Assignment = new SubmissionAssignmentDto
            {
                AssignmentId = assignment.AssignmentId,
                Title = assignment.Title,
                MaxPoints = assignment.MaxPoints
            },
            RepositoryUrl = submission.RepositoryUrl,
            SubmittedAt = submission.SubmittedAt,
            Status = submission.Status,
            Score = submission.Score,
            Feedback = submission.Feedback
        };

        return (result, null, 201);
    }

    public async Task<(SubmissionDto? Result, string? Error, int StatusCode)> GradeSubmissionAsync(int submissionId, GradeSubmissionDto dto)
    {
        var submission = await _context.Submissions
            .Include(s => s.Student)
            .Include(s => s.Assignment)
            .FirstOrDefaultAsync(s => s.SubmissionId == submissionId);

        if (submission == null)
            return (null, "Submission not found", 404);
        if (dto.Score < 0)
            return (null, "Score cannot be negative", 400);
        if (dto.Score > submission.Assignment.MaxPoints)
            return (null, $"Score cannot exceed max points ({submission.Assignment.MaxPoints})", 400);

        submission.Score = dto.Score;
        submission.Feedback = dto.Feedback;
        submission.Status = "Graded";

        await _context.SaveChangesAsync();

        var result = new SubmissionDto
        {
            SubmissionId = submission.SubmissionId,
            Student = new SubmissionStudentDto
            {
                StudentId = submission.Student.StudentId,
                IndexNumber = submission.Student.IndexNumber,
                FullName = submission.Student.FullName
            },
            Assignment = new SubmissionAssignmentDto
            {
                AssignmentId = submission.Assignment.AssignmentId,
                Title = submission.Assignment.Title,
                MaxPoints = submission.Assignment.MaxPoints
            },
            RepositoryUrl = submission.RepositoryUrl,
            SubmittedAt = submission.SubmittedAt,
            Status = submission.Status,
            Score = submission.Score,
            Feedback = submission.Feedback
        };

        return (result, null, 200);
    }

    public async Task<(string? Error, int StatusCode)> DeleteSubmissionAsync(int submissionId)
    {
        var submission = await _context.Submissions.FindAsync(submissionId);

        if (submission == null)
            return ("Submission not found", 404);
        if (submission.Status == "Graded")
            return ("Cannot delete a graded submission", 400);

        _context.Submissions.Remove(submission);
        await _context.SaveChangesAsync();

        return (null, 204);
    }
}
