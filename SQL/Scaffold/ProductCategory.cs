using System;
using System.Collections.Generic;

namespace SchemaDemo.Scaffold;

public partial class ProductCategory
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string Category { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
