using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class Propensitye
{
    public int Id { get; set; }

    public string Propensity { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
