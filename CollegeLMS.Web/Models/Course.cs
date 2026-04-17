using System.ComponentModel.DataAnnotations;

namespace CollegeLMS.Web.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Course Name")]
        public string CourseName { get; set; } = string.Empty;

        [Range(1, 7, ErrorMessage = "Duration must be between 1 and 7 years")]
        [Display(Name = "Duration (Years)")]
        public int DurationYears { get; set; }

        // Relationship to Department
        public int DepartmentId { get; set; }
        public virtual Department? Department { get; set; }

        public virtual ICollection<Module> Modules { get; set; } = new List<Module>();
    }
}
