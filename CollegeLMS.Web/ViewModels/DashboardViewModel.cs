using CollegeLMS.Web.Models;

namespace CollegeLMS.Web.ViewModels
{
    public class DashboardViewModel
    {
        public int StudentCount { get; set; }
        public int CourseCount { get; set; }
        public int ModuleCount { get; set; }
        public int DepartmentCount { get; set; }
        public int LecturerCount { get; set; }

        public List<Student> RecentStudents { get; set; } = new();
        public List<Module> RecentModules { get; set; } = new();
    }
}

