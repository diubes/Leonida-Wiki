using System;
using System.Collections.Generic;

namespace SchemaDemo.Scaffold;

public partial class Article
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Original { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string Image { get; set; } = null!;

    public string Intro { get; set; } = null!;

    public string Body { get; set; } = null!;
}
