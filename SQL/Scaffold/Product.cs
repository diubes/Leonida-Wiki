using System;
using System.Collections.Generic;

namespace SchemaDemo.Scaffold;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Image { get; set; } = null!;

    public int Price { get; set; }

    public virtual ICollection<Line> Lines { get; set; } = new List<Line>();

    public virtual ProductCategory? ProductCategory { get; set; }
}
