using Microsoft.AspNetCore.Mvc;
using WebApplicationStudents.Data;
using WebApplicationStudents.Models;
using WebApplicationStudents.ViewModels;

namespace WebApplicationStudents.Controllers;

public class StudentController : Controller
{
    private readonly UniDbContext _dbContext;

    public StudentController(UniDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    
    // GET
    [HttpGet]
    public IActionResult StudentList()
    {
        var students = _dbContext.Students.ToList();
        
        return View(students);
    }

    [HttpGet]
    public IActionResult CreatingStudent()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var student = _dbContext.Students.Find(id);
        if (student is null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpGet]
    public IActionResult GradeStudent(int id)
    {
        var student = _dbContext.Students.Find(id);
        if (student is null)
        {
            return NotFound();
        }

        var grades = new GradeStudentViewModel()
        {
            StudentId = id,
            Student = student
        };

        return View(grades);
    }

    [HttpPost]
    public IActionResult CreatingStudent(CreateStudentViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var student = new Student()
        {
            CourseTitle = vm.CourseTitle,
            GroupTitle = vm.GroupTitle,
            FirstName = vm.FirstName,
            LastName = vm.LastName
        };

        _dbContext.Students.Add(student);
        _dbContext.SaveChanges();

        return RedirectToAction(nameof(StudentList));
    }

    [HttpPost]
    public IActionResult GradeStudent(GradeStudentViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var grade = new Grade()
        {
            StudentId = vm.StudentId,
            Algeom = vm.Algeom,
            Calculus = vm.Calculus,
            UkrainianLang = vm.UkrainianLang,
            Programming = vm.Programming,
            Physics = vm.Physics,
            Fhl = vm.Fhl,
            DiscretMath = vm.DiscretMath,
            AvgGrade = (vm.Algeom+vm.Calculus+vm.Programming+vm.Physics+vm.DiscretMath+vm.Fhl+vm.UkrainianLang)/7
        };

        _dbContext.Grades.Add(grade);
        _dbContext.SaveChanges();

        return RedirectToAction(nameof(StudentList));

    }
}