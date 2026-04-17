using System.ComponentModel.DataAnnotations;

namespace CollegeLMS.Web.Models
{
    public class Lecturer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
        public virtual Department? Department { get; set; }
    }
}