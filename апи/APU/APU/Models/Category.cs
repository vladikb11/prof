using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class Category
{
    public int Id { get; set; }

    public string Categories { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
