using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace project.Models;

public partial class Supplier
{
    public int S_Id { get; set; }

    public string S_Name { get; set; } = null!;

    [Required, StringLength(20)]
    public string Phone { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int Tax_No { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
