using System;
using System.Collections.Generic;

namespace APU.Models;

public partial class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Patronimic { get; set; }

    public string? Email { get; set; }

    public int UserRoleId { get; set; }

    public string? PhoneNumber { get; set; }

    public string? ContactData { get; set; }

    public string? Login { get; set; }

    public string? Password { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();

    public virtual UserRole UserRole { get; set; } = null!;
}
