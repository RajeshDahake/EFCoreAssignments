namespace UniversityEnrollment.Models;

public class Course
{
    public int CourseId { get; set; }

    public string Title { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    public Department Department { get; set; } = null!;

    public ICollection<Enrollment> Enrollments { get; set; }
        = new List<Enrollment>();
}