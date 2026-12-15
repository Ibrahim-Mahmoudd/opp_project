using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace project.Models;

public partial class Product
{
    public int P_Id { get; set; }

    public string P_Name { get; set; } = null!;

    public int Cost_Price { get; set; }

    public int Selling_Price { get; set; }

    public int Tax_Rate { get; set; }

    public int C_Id { get; set; }

    [ValidateNever]
    public virtual Category C_IdNavigation { get; set; } = null!;

    public virtual ICollection<Inv_Tran> Inv_Trans { get; set; } = new List<Inv_Tran>();

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    public virtual ICollection<Purchase_Detail> Purchase_Details { get; set; } = new List<Purchase_Detail>();

    public virtual ICollection<Sale_Detail> Sale_Details { get; set; } = new List<Sale_Detail>();

    public virtual ICollection<Trans_Detail> Trans_Details { get; set; } = new List<Trans_Detail>();
}
