using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class Brand
{
    public int Id { get; set; }

    public string Brand1 { get; set; } = null!;

    public virtual ICollection<Model> Models { get; set; } = new List<Model>();
}
