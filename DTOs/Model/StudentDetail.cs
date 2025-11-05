using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace VisualAPPAPI.Model
{
    public class StudentDetail
    {
        public int Id { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        [ForeignKey("StudentMaster")]
        public int StuId { get; set; }
        [JsonIgnore]
        public StudentMaster? StudentMaster { get; set; }
    }
}
