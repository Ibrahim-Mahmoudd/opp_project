using System;
using System.Collections.Generic;

namespace project.Models;

public partial class User
{
    public int User_Id { get; set; }

    public string F_Name { get; set; } = null!;

    public string L_Name { get; set; } = null!;

    public int Phone { get; set; }

    public string Email { get; set; } = null!;

    public int R_Id { get; set; }

    public int B_Id { get; set; }

    public virtual ICollection<Branch> Branches { get; set; } = new List<Branch>();

    public virtual ICollection<Inv_Tran> Inv_Trans { get; set; } = new List<Inv_Tran>();

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
