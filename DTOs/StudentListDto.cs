namespace VisualAPPAPI.DTOs
{
    public class StudentListDto
    {
        public int StuId { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string? Address { get; set; }
        public string StateId { get; set; }
        public string PhoneNumber { get; set; } = "";
        public string? PhotoPath { get; set; }
        public string Subjects { get; set; } = "";
    }
}
