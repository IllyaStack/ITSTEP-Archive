using Microsoft.AspNetCore.Mvc.Rendering;

namespace HomeworkChekingAsATecher.ViewModels
{
    public class AssignStudentsToTeacherViewModel
    {
        public int TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public List<string>? SelectedStudentIds { get; set; }
        public List<SelectListItem>? AllStudents { get; set; }
    }
}