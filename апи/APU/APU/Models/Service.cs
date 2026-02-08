using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class Service
{
    public int Id { get; set; }

    public int ServiceTime { get; set; }

    public DateOnly NextServiceDate { get; set; }

    public int UserId { get; set; }

    public DateOnly LastServiceDate { get; set; }

    public string? Description { get; set; }

    public string? Problem { get; set; }

    public int? VendingMachineId { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual VendingMachine? VendingMachine { get; set; }
}
