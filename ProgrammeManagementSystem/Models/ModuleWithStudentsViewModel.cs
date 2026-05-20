using System.ComponentModel.DataAnnotations;

namespace ProgrammeManagementSystem.Models
{
    public class ModuleWithStudentsViewModel
    {
        public Module? Module { get; set; }
        public List<Student?> Students { get; set; } = new List<Student?>();
        public int StudentCount => Students.Count(s => s != null);
    }
}