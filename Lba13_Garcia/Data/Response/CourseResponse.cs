namespace Lba13_Garcia.Data.Response
{
    public class CourseResponse
    {
        public int IdCourse { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Credit { get; set; }
        public bool IsActive { get; set; }
    }
}