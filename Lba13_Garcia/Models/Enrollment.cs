namespace Lba13_Garcia.Models
{
    public class Enrollment
    {
        public int IdEnrollment { get; set; }
        public int Student_IdStudent { get; set; }
        public int Course_IdCourse { get; set; }
        public DateTime Date { get; set; }

        public Student Student { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }
}