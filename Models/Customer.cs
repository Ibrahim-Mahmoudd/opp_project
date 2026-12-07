using System;
using System.Collections.Generic;

namespace project.Models;

public partial class Customer
{
    public int C_Id { get; set; }

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    public int Phone { get; set; }

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
