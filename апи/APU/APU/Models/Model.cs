using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class Model
{
    public int Id { get; set; }

    public int BrandId { get; set; }

    public string Model1 { get; set; } = null!;

    public virtual Brand Brand { get; set; } = null!;

    public virtual ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}
