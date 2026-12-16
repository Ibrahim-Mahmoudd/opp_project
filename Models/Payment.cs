using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace project.Models;

public partial class Payment
{
    public int Pay_Id { get; set; }

    public DateOnly Pay_Date { get; set; }

    [Range(0, int.MaxValue)]
    public int Amount { get; set; }

    [Range(1, 4)]
    public int Payment_Method { get; set; }

    public int Reference_No { get; set; }

    public string Notes { get; set; } = null!;

    public int S_Id { get; set; }

    [ValidateNever]
    public virtual Sale S_IdNavigation { get; set; } = null!;
}
