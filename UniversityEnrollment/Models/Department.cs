namespace UniversityEnrollment.Models;

public class Department
{
    public int DepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<Course> Courses { get; set; }
        = new List<Course>();
}