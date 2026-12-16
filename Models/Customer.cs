using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace project.Models;

public partial class Customer
{
    public int C_Id { get; set; }

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    [Required, StringLength(20)]
    public string Phone { get; set; } = null!;

    public int? B_Id { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual Branch? B_IdNavigation { get; set; }

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
