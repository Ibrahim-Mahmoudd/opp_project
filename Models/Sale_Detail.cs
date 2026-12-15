using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace project.Models;

public partial class Sale_Detail
{
    public int SD_Id { get; set; }

    public string Quantity { get; set; } = null!;

    public int Unit_Price { get; set; }

    public int Discount { get; set; }

    public int Tax_Amount { get; set; }

    public int Line_Total { get; set; }

    public int S_Id { get; set; }

    public int P_Id { get; set; }

    [ValidateNever]
    public virtual Product P_IdNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual Sale S_IdNavigation { get; set; } = null!;
}
