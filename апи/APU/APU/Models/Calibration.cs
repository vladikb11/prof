using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class Calibration
{
    public int Id { get; set; }

    public int? CalibrationInterval { get; set; }

    public DateOnly LastCalibrationDate { get; set; }

    public int UserId { get; set; }

    public int VendingMachineId { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual VendingMachine VendingMachine { get; set; } = null!;
}
