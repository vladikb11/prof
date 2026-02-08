using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class MachineStatus
{
    public int Id { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}
