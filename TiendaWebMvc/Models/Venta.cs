using System;
using System.Collections.Generic;

namespace TiendaWebMvc.Models;

public partial class Venta
{
    public int Id { get; set; }

    public int? ClienteId { get; set; }

    public int? ProductoId { get; set; }

    public DateTime? FechaVenta { get; set; }
}
