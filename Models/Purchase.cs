using System;
using System.Collections.Generic;

namespace project.Models;

public partial class Purchase
{
    public int P_Id { get; set; }

    public DateOnly P_Date { get; set; }

    public string Status { get; set; } = null!;

    public int Total_Amount { get; set; }

    public int Paid_Amount { get; set; }

    public int S_Id { get; set; }

    public virtual ICollection<Purchase_Detail> Purchase_Details { get; set; } = new List<Purchase_Detail>();

    public virtual Supplier S_IdNavigation { get; set; } = null!;

    public virtual ICollection<Stock_Tran> Stock_Trans { get; set; } = new List<Stock_Tran>();
}
