namespace Lba13_Garcia.Models
{
    public class Course
    {
        public int IdCourse { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Credit { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}