using System;
using System.Collections.Generic;

namespace TiendaWebMvc.Models;

public partial class Auditorium
{
    public int Id { get; set; }

    public string? TablaAfectada { get; set; }

    public string? Accion { get; set; }

    public string? Usuario { get; set; }

    public DateTime? Fecha { get; set; }
}
