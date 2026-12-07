using System;
using System.Collections.Generic;

namespace project.Models;

public partial class Supplier
{
    public int S_Id { get; set; }

    public string S_Name { get; set; } = null!;

    public int Phone { get; set; }

    public string Address { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int Tax_No { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
