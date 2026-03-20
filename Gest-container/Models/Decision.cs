using System;
using System.Collections.Generic;

namespace Gest_container.Models;

public partial class Decision
{
    public int NumInspection { get; set; }

    public int NumContainer { get; set; }

    public string CodeTravaux { get; set; } = null!;

    public DateOnly? DateEnvoie { get; set; }

    public DateOnly? DateRetour { get; set; }

    public string? CommentaireDecision { get; set; }

    public virtual Travaux CodeTravauxNavigation { get; set; } = null!;

    public virtual Inspection Inspection { get; set; } = null!;
}
