using System.ComponentModel.DataAnnotations;

namespace CollegeLMS.Web.Models
{
    public class Module
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Module ID")]
        public string ModuleID { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Module Name")]
        public string ModuleName { get; set; } = string.Empty;

        public int Credits { get; set; }

        // Foreign key to Course
        [Display(Name = "Course")]
        public int CourseId { get; set; }
        public virtual Course? Course { get; set; }

        // Link to a Lecturer
        [Display(Name = "Lecturer")]
        public int? LecturerId { get; set; }
        public virtual Lecturer? Lecturer { get; set; }

        // Optional single-student enrollment (current schema)
        [Display(Name = "Student")]
        public int? StudentId { get; set; }
        public virtual Student? Student { get; set; }
    }
}

