using System.ComponentModel.DataAnnotations;

namespace VisualAPPAPI.Model
{
    public class StudentMaster
   {
        public int StuId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public int Age { get; set; }
        public string? Address { get; set; }
        [Required]
        public string StateId { get; set; }
        [Required]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; } = string.Empty;
        public string? PhotoPath { get; set; }
        public ICollection<StudentDetail> Subjects { get; set; } = new List<StudentDetail>();
    }
}
