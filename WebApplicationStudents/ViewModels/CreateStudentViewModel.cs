using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationStudents.ViewModels;

public class CreateStudentViewModel
{
    [Required(ErrorMessage = "Enter your last name")]
    [StringLength(15, MinimumLength = 3,ErrorMessage = "Last name must be between 3 and 15 symbols")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "Enter your first name")]
    [StringLength(10, MinimumLength = 2,ErrorMessage = "First name must be between 2 and 10 symbols")]
    public string FirstName { get; set; } = null!;
    
    [Required(ErrorMessage = "Enter your course title")]
    [StringLength(6, MinimumLength = 6,ErrorMessage = "Course title must be 6 symbols")]
    public string CourseTitle { get; set; } = null!;

    [Required(ErrorMessage = "Enter your group title")]
    [StringLength(5, MinimumLength = 5,ErrorMessage = "Group title must be 5 symbols")]
    public string GroupTitle { get; set; } = null!;
}