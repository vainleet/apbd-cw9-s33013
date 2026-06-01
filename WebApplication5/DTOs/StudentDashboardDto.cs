namespace WebApplication5.DTOs;

public class StudentEnrollmentDto
{
    public int EnrollmentId { get; set; }
    public int CourseId { get; set; }
    public string CourseName { get; set; } = null!;
    public string CourseCode { get; set; } = null!;
    public DateOnly EnrolledAt { get; set; }
    public string Status { get; set; } = null!;
}

public class StudentSubmissionSummaryDto
{
    public int SubmissionId { get; set; }
    public int AssignmentId { get; set; }
    public string AssignmentTitle { get; set; } = null!;
    public string RepositoryUrl { get; set; } = null!;
    public string Status { get; set; } = null!;
    public int? Score { get; set; }
}

public class StudentDashboardDto
{
    public int StudentId { get; set; }
    public string IndexNumber { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public bool IsActive { get; set; }
    public List<StudentEnrollmentDto> Enrollments { get; set; } = new();
    public List<StudentSubmissionSummaryDto> Submissions { get; set; } = new();
}
