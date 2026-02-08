using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class MachineType
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public virtual ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}
