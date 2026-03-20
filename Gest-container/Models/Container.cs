using System;
using System.Collections.Generic;

namespace Gest_container.Models;

public partial class Container
{
    public int NumContainer { get; set; }

    public DateOnly? DateAchat { get; set; }

    public string? TypeContainer { get; set; }

    public DateOnly? DateDerniereInsp { get; set; }

    public virtual ICollection<Declaration> Declarations { get; set; } = new List<Declaration>();

    public virtual ICollection<Inspection> Inspections { get; set; } = new List<Inspection>();

    public virtual ICollection<Travaux> Travauxes { get; set; } = new List<Travaux>();
}
