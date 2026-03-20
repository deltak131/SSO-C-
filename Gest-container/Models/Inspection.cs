using System;
using System.Collections.Generic;

namespace Gest_container.Models;

public partial class Inspection
{
    public int NumInspection { get; set; }

    public int NumContainer { get; set; }

    public DateOnly? DateInspection { get; set; }

    public string? CommentairePostInspection { get; set; }

    public string? Avis { get; set; }

    public string? LibelleEtat { get; set; }

    public string? LibelleMotif { get; set; }

    public virtual ICollection<Decision> Decisions { get; set; } = new List<Decision>();

    public virtual Container NumContainerNavigation { get; set; } = null!;
}
