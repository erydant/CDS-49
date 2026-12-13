using System;
using System.Collections.Generic;

namespace AP3_AppliC.Entities;

public partial class TypeDemande
{
    public int Idtypedemande { get; set; }

    public string Nomtypedemande { get; set; } = null!;

    public virtual ICollection<Demander> Demanders { get; set; } = new List<Demander>();
}
