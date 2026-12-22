using System;
using System.Collections.Generic;

namespace SchemaDemo.Scaffold;

public partial class Member
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int IsAdmin { get; set; }

    public string PasswordHash { get; set; } = null!;

    public string Stamp { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
