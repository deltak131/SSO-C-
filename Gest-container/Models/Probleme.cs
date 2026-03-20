using System;
using System.Collections.Generic;

namespace Gest_container.Models;

public partial class Probleme
{
    public int CodeProbleme { get; set; }

    public string? LibelleProbleme { get; set; }

    public virtual ICollection<Declaration> Declarations { get; set; } = new List<Declaration>();
}
