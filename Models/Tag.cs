using System;
using System.Collections.Generic;

namespace Pract15.Models;

public partial class Tag
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    public virtual ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
}
