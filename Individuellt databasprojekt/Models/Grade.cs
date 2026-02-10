using System;
using System.Collections.Generic;

namespace Individuellt_databasprojekt.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public int StudentId { get; set; }

    public int SubjectId { get; set; }

    public int TeacherId { get; set; }

    public string GradeValue { get; set; } = null!;

    public DateOnly GradeDate { get; set; }

    public virtual Student Student { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;

    public virtual Staff Teacher { get; set; } = null!;
}
