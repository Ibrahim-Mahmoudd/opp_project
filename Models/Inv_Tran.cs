using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace project.Models;

public partial class Inv_Tran
{
    public int T_Id { get; set; }

    public string Trans_Type { get; set; } = null!;

    [Range(typeof(decimal), "0.001", "999999999999999.999")]
    public decimal Quantity { get; set; }

    [Range(typeof(decimal), "0", "999999999999999.999")]
    public decimal Current_Balance { get; set; }

    public int Reference_Id { get; set; }

    public string Created_At { get; set; } = null!;

    public int B_Id { get; set; }

    public int P_Id { get; set; }

    public int User_Id { get; set; }

    [ValidateNever]
    public virtual Branch B_IdNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual Product P_IdNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual User User { get; set; } = null!;
}
