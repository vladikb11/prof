using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class ManufactureCompani
{
    public int Id { get; set; }

    public string Company { get; set; } = null!;

    public virtual ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}
