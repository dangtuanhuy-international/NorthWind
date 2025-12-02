using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace NorthWind.Infrastructure.Persistence.Entities;

[Keyless]
public partial class Current_Product_List
{
    public int ProductID { get; set; }

    [StringLength(40)]
    public string ProductName { get; set; } = null!;
}