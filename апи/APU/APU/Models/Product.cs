using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class Product
{
    public int Id { get; set; }

    public int CategorieId { get; set; }

    public string Count { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public int? PropensityId { get; set; }

    public string? MinimalCount { get; set; }

    public string? ProductName { get; set; }

    public virtual Category Categorie { get; set; } = null!;

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual Propensitye? Propensity { get; set; }
}
