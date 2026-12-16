using System.ComponentModel.DataAnnotations;

namespace project.Models;

public class InventoryTransactionInput
{
    [Required]
    [RegularExpression("^(In|Out|Adjustment)$")]
    public string Trans_Type { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "999999999999999.999")]
    public decimal Quantity { get; set; }

    [Range(0, int.MaxValue)]
    public int Reference_Id { get; set; }

    [Required]
    public string Created_At { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int B_Id { get; set; }

    [Range(1, int.MaxValue)]
    public int P_Id { get; set; }

    [Range(1, int.MaxValue)]
    public int User_Id { get; set; }
}
