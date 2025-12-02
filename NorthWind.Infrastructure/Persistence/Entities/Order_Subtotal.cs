using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace NorthWind.Infrastructure.Persistence.Entities;

[Keyless]
public partial class Order_Subtotal
{
    public int OrderID { get; set; }

    [Column(TypeName = "money")]
    public decimal? Subtotal { get; set; }
}