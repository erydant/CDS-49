using System;
using System.Collections.Generic;

namespace AP3_AppliC.Entities;

public partial class Admin
{
    public int IdAdmin { get; set; }

    public string Email { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Mdp { get; set; } = null!;

    public virtual ICollection<Otp> Otps { get; set; } = new List<Otp>();
}
