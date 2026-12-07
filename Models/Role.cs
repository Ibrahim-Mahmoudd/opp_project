using System;
using System.Collections.Generic;

namespace project.Models;

public partial class Role
{
    public int R_Id { get; set; }

    public string R_Name { get; set; } = null!;

    public string Description { get; set; } = null!;
}
