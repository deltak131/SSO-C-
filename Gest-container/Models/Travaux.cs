using System;
using System.Collections.Generic;

namespace Gest_container.Models;

public partial class Travaux
{
    public string CodeTravaux { get; set; } = null!;

    public string? LibelleTravaux { get; set; }

    public int? DureeImmobilisation { get; set; }

    public int? NumContainer { get; set; }

    public int? NumInspection { get; set; }

    public virtual ICollection<Decision> Decisions { get; set; } = new List<Decision>();

    public virtual Container? NumContainerNavigation { get; set; }
}
