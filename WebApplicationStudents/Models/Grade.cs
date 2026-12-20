using System;
using System.Collections.Generic;

namespace WebApplicationStudents.Models;

public partial class Grade
{
    public int Id { get; set; }

    public int? StudentId { get; set; }

    public decimal AvgGrade { get; set; }

    public decimal Calculus { get; set; }

    public decimal Algeom { get; set; }

    public decimal UkrainianLang { get; set; }

    public decimal Physics { get; set; }

    public decimal Fhl { get; set; }

    public decimal DiscretMath { get; set; }

    public decimal Programming { get; set; }

    public virtual Student? Student { get; set; }
}
