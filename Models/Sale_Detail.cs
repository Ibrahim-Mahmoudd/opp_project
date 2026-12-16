using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace project.Models;

public partial class Sale_Detail
{
    public int SD_Id { get; set; }

    [Range(typeof(decimal), "0.001", "999999999999999.999")]
    public decimal Quantity { get; set; }

    public int Unit_Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Discount { get; set; }

    [Range(0, int.MaxValue)]
    public int Tax_Amount { get; set; }

    public int Line_Total { get; set; }

    public int S_Id { get; set; }

    public int P_Id { get; set; }

    [ValidateNever]
    public virtual Product P_IdNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual Sale S_IdNavigation { get; set; } = null!;
}
