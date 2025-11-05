namespace VisualAPPAPI.DTOs
{
    public class SingleStudentDTO
    {
        public int StuId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string? Address { get; set; }
        public string StateId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Photo { get; set; }
        public List<string>? Subjects { get; set; }
    }
}
