using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace project.Models;

public partial class Purchase_Detail
{
    public int PD_Id { get; set; }

    [Range(typeof(decimal), "0.001", "999999999999999.999")]
    public decimal Quantity { get; set; }

    [Range(0, int.MaxValue)]
    public int Cost_Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Discount { get; set; }

    [Range(0, int.MaxValue)]
    public int Tax_Amount { get; set; }

    public int Line_Total { get; set; }

    public int Purchase_P_Id { get; set; }

    public int Product_P_Id { get; set; }

    [ValidateNever]
    public virtual Product Product_P { get; set; } = null!;

    [ValidateNever]
    public virtual Purchase Product_PNavigation { get; set; } = null!;
}
