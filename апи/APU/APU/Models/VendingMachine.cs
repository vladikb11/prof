using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class VendingMachine
{
    public int Id { get; set; }

    public string SerialNumber { get; set; } = null!;

    public string InventoryNumber { get; set; } = null!;

    public int ManufacturCompanyId { get; set; }

    public DateOnly DateOfComposity { get; set; }

    public DateOnly? DateOfCommision { get; set; }

    public int OperatindTime { get; set; }

    public int StatusId { get; set; }

    public int CountryId { get; set; }

    public string? Location { get; set; }

    public int MachineTypeId { get; set; }

    public decimal? TotalProfit { get; set; }

    public int ModelId { get; set; }

    public virtual Countri Country { get; set; } = null!;

    public virtual MachineType MachineType { get; set; } = null!;

    public virtual ManufactureCompani ManufacturCompany { get; set; } = null!;

    public virtual Model Model { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();

    public virtual MachineStatus Status { get; set; } = null!;
}
