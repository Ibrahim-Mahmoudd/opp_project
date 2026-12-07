using System;
using System.Collections.Generic;

namespace project.Models;

public partial class Inv_Tran
{
    public int T_Id { get; set; }

    public string Trans_Type { get; set; } = null!;

    public string Quantity { get; set; } = null!;

    public string Current_Balance { get; set; } = null!;

    public int Reference_Id { get; set; }

    public string Created_At { get; set; } = null!;

    public int B_Id { get; set; }

    public int P_Id { get; set; }

    public int User_Id { get; set; }

    public virtual Branch B_IdNavigation { get; set; } = null!;

    public virtual Product P_IdNavigation { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
