using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class PaimentMethod
{
    public int Id { get; set; }

    public string PaimentMethod1 { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
