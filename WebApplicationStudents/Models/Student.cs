using System;
using System.Collections.Generic;

namespace WebApplicationStudents.Models;

public partial class Student
{
    public int Id { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string CourseTitle { get; set; } = null!;

    public string GroupTitle { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
