using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace project.Models;

public partial class Branch
{
    [Range(1, int.MaxValue)]
    public int B_Id { get; set; }

    [Required, StringLength(10)]
    public string B_Name { get; set; } = null!;

    [Required, StringLength(20)]
    public string Phone { get; set; } = null!;

    [Required, StringLength(50)]
    public string Address { get; set; } = null!;

    [Required, StringLength(50), EmailAddress]
    public string Email { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int Manager_Id { get; set; }

    public virtual ICollection<Inv_Tran> Inv_Trans { get; set; } = new List<Inv_Tran>();

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    [ValidateNever]
    public virtual User Manager { get; set; } = null!;

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual ICollection<Stock_Tran> Stock_Trans { get; set; } = new List<Stock_Tran>();
}
