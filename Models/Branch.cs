using System;
using System.Collections.Generic;

namespace project.Models;

public partial class Branch
{
    public int B_Id { get; set; }

    public string B_Name { get; set; } = null!;

    public int Phone { get; set; }

    public string Address { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int Manager_Id { get; set; }

    public virtual ICollection<Inv_Tran> Inv_Trans { get; set; } = new List<Inv_Tran>();

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    public virtual User Manager { get; set; } = null!;

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual ICollection<Stock_Tran> Stock_Trans { get; set; } = new List<Stock_Tran>();
}
