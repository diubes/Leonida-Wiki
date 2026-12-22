using System;
using System.Collections.Generic;

namespace SchemaDemo.Scaffold;

public partial class Order
{
    public int Id { get; set; }

    public int MemberId { get; set; }

    public string Customer { get; set; } = null!;

    public string Pickup { get; set; } = null!;

    public string Created { get; set; } = null!;

    public string Status { get; set; } = null!;

    public virtual ICollection<Line> Lines { get; set; } = new List<Line>();

    public virtual Member Member { get; set; } = null!;
}
