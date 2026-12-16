using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace project.Models;

public partial class Stock_Tran
{
    public int Trans_Id { get; set; }

    public DateOnly Trans_Date { get; set; }

    [ValidateNever]
    public string Status { get; set; } = null!;

    public int From_B_Id { get; set; }

    public int To_B_Id { get; set; }

    [ValidateNever]
    public virtual Purchase From_B { get; set; } = null!;

    [ValidateNever]
    public virtual Branch To_B { get; set; } = null!;

    public virtual ICollection<Trans_Detail> Trans_Details { get; set; } = new List<Trans_Detail>();
}
