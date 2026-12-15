using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace project.Models;

public partial class Sale
{
    public int S_Id { get; set; }

    public DateOnly Sale_Date { get; set; }

    public string Status { get; set; } = null!;

    public int Sub_Total { get; set; }

    public int Discount { get; set; }

    public int Tax_Amount { get; set; }

    public int Grand_Total { get; set; }

    public int C_Id { get; set; }

    public int User_Id { get; set; }

    public int B_Id { get; set; }

    [ValidateNever]
    public virtual Branch B_IdNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual Customer C_IdNavigation { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<Sale_Detail> Sale_Details { get; set; } = new List<Sale_Detail>();

    [ValidateNever]
    public virtual User User { get; set; } = null!;
}
