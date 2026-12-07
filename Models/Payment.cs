using System;
using System.Collections.Generic;

namespace project.Models;

public partial class Payment
{
    public int Pay_Id { get; set; }

    public DateOnly Pay_Date { get; set; }

    public int Amount { get; set; }

    public int Payment_Method { get; set; }

    public int Reference_No { get; set; }

    public string Notes { get; set; } = null!;

    public int S_Id { get; set; }

    public virtual Sale S_IdNavigation { get; set; } = null!;
}
