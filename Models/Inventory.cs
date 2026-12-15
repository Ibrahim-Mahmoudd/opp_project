using System;
using System.Collections.Generic;
using System.Globalization;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace project.Models;

public partial class Inventory
{
    public int Inv_Id { get; set; }

    [Range(typeof(decimal), "0", "999999999999999.999")]
    public decimal Quantity { get; set; }

    public int Last_Update { get; set; }

    public string Last_UpdateDisplay => DateTime.TryParseExact(
        Last_Update.ToString(CultureInfo.InvariantCulture),
        "yyyyMMdd",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out var date)
        ? date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)
        : Last_Update.ToString(CultureInfo.InvariantCulture);

    public int B_Id { get; set; }

    public int P_Id { get; set; }

    [ValidateNever]
    public virtual Branch B_IdNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual Product P_IdNavigation { get; set; } = null!;
}
