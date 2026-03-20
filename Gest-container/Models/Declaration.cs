using System;
using System.Collections.Generic;

namespace Gest_container.Models;

public partial class Declaration
{
    public int CodeDeclaration { get; set; }

    public string? CommentaireDeclaration { get; set; }

    public DateOnly? DateDeclaration { get; set; }

    public bool? Urgence { get; set; }

    public bool? Traite { get; set; }

    public int? CodeProbleme { get; set; }

    public int? NumContainer { get; set; }

    public string CodeDocker { get; set; } = null!;

    public virtual Probleme? CodeProblemeNavigation { get; set; }

    public virtual Container? NumContainerNavigation { get; set; }
}
