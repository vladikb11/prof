using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class Order
{
    public int Id { get; set; }

    public int VendingMachineId { get; set; }

    public int UserId { get; set; }

    public DateTime OrderDateTime { get; set; }

    public int PainmentMethodId { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual PaimentMethod PainmentMethod { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual VendingMachine VendingMachine { get; set; } = null!;
}
