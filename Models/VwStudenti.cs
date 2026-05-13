using System;
using System.Collections.Generic;

namespace Api.Models;

public partial class VwStudenti
{
    public int StudenteId { get; set; }

    public string? NomeDelloStudente { get; set; }

    public string Cognome { get; set; } = null!;

    public string DataDiNascita { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string CodiceFiscale { get; set; } = null!;

    public string? Genere { get; set; }
}
