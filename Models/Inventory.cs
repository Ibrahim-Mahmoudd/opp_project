using System;
using System.Collections.Generic;

namespace project.Models;

public partial class Inventory
{
    public int Inv_Id { get; set; }

    public string Quantity { get; set; } = null!;

    public int Last_Update { get; set; }

    public int B_Id { get; set; }

    public int P_Id { get; set; }

    public virtual Branch B_IdNavigation { get; set; } = null!;

    public virtual Product P_IdNavigation { get; set; } = null!;
}
