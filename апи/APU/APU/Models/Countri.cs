using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class Countri
{
    public int Id { get; set; }

    public string Country { get; set; } = null!;

    public virtual ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}
