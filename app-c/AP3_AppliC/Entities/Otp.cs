using System;
using System.Collections.Generic;

namespace AP3_AppliC.Entities;

public partial class Otp
{
    public int IdOtp { get; set; }

    public int IdAdmin { get; set; }

    public string CodeOtp { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public DateTime DateExpiration { get; set; }

    public bool? Utilise { get; set; }

    public virtual Admin IdAdminNavigation { get; set; } = null!;
}
