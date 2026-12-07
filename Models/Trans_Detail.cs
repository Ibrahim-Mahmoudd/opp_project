using System;
using System.Collections.Generic;

namespace project.Models;

public partial class Trans_Detail
{
    public int TD_Id { get; set; }

    public string Quantity { get; set; } = null!;

    public int Unit_Cost { get; set; }

    public int Trans_Id { get; set; }

    public int P_Id { get; set; }

    public virtual Product P_IdNavigation { get; set; } = null!;

    public virtual Stock_Tran Trans { get; set; } = null!;
}
