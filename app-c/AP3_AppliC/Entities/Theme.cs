using System;
using System.Collections.Generic;

namespace AP3_AppliC.Entities;

public partial class Theme
{
    public int Idtheme { get; set; }

    public string Libelletheme { get; set; } = null!;

    public string? Imagetheme { get; set; }

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
}
