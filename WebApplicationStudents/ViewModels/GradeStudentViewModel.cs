using System.ComponentModel.DataAnnotations;
using WebApplicationStudents.Models;

namespace WebApplicationStudents.ViewModels;

public class GradeStudentViewModel
{
    public int? StudentId { get; set; }
    
    public Student? Student { get; set; }
    
    [Required(ErrorMessage = "Enter your grade")]
    [Range(0,100,ErrorMessage = "Grade must be between 0 and 100")]
    public decimal Calculus { get; set; }

    [Required(ErrorMessage = "Enter your grade")]
    [Range(0,100,ErrorMessage = "Grade must be between 0 and 100")]
    public decimal Algeom { get; set; }

    [Required(ErrorMessage = "Enter your grade")]
    [Range(0,100,ErrorMessage = "Grade must be between 0 and 100")]
    public decimal UkrainianLang { get; set; }

    [Required(ErrorMessage = "Enter your grade")]
    [Range(0,100,ErrorMessage = "Grade must be between 0 and 100")]
    public decimal Physics { get; set; }

    [Required(ErrorMessage = "Enter your grade")]
    [Range(0,100,ErrorMessage = "Grade must be between 0 and 100")]
    public decimal Fhl { get; set; }

    [Required(ErrorMessage = "Enter your grade")]
    [Range(0,100,ErrorMessage = "Grade must be between 0 and 100")]
    public decimal DiscretMath { get; set; }

    [Required(ErrorMessage = "Enter your grade")]
    [Range(0,100,ErrorMessage = "Grade must be between 0 and 100")]
    public decimal Programming { get; set; }
}