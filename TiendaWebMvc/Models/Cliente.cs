using System;
using System.Collections.Generic;

namespace TiendaWebMvc.Models;

public partial class Cliente
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public string? Email { get; set; }
}
