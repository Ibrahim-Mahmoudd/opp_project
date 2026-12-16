using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace project.Models;

public partial class Trans_Detail
{
    public int TD_Id { get; set; }

    [Range(typeof(decimal), "0.001", "999999999999999.999")]
    public decimal Quantity { get; set; }

    public int Unit_Cost { get; set; }

    public int Trans_Id { get; set; }

    public int P_Id { get; set; }

    [ValidateNever]
    public virtual Product P_IdNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual Stock_Tran Trans { get; set; } = null!;
}
