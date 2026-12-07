using System;
using System.Collections.Generic;

namespace project.Models;

public partial class Category
{
    public int C_Id { get; set; }

    public string C_Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
