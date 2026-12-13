using System;
using System.Collections.Generic;

namespace AP3_AppliC.Entities;

public partial class Demander
{
    public int Iddemande { get; set; }

    public int Idtypedemande { get; set; }

    public int Ideleve { get; set; }

    public DateTime Datecreationdemande { get; set; }

    public string? Commentaire { get; set; }

    public bool Etatdemande { get; set; }

    public virtual Eleve IdeleveNavigation { get; set; } = null!;
    public virtual TypeDemande IdtypedemandeNavigation { get; set; } = null!;
}
