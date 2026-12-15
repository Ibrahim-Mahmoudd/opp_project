using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace project.Models;

public partial class Purchase_Detail
{
    public int PD_Id { get; set; }

    [Range(typeof(decimal), "0.001", "999999999999999.999")]
    public decimal Quantity { get; set; }

    public int Cost_Price { get; set; }

    public int Discount { get; set; }

    public int Tax_Amount { get; set; }

    public int Line_Total { get; set; }

    public int Purchase_P_Id { get; set; }

    public int Product_P_Id { get; set; }

    public virtual Product Product_P { get; set; } = null!;

    public virtual Purchase Product_PNavigation { get; set; } = null!;
}
