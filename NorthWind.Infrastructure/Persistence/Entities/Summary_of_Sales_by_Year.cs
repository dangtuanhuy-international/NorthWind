using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace NorthWind.Infrastructure.Persistence.Entities;

[Keyless]
public partial class Summary_of_Sales_by_Year
{
    [Column(TypeName = "datetime")]
    public DateTime? ShippedDate { get; set; }

    public int OrderID { get; set; }

    [Column(TypeName = "money")]
    public decimal? Subtotal { get; set; }
}