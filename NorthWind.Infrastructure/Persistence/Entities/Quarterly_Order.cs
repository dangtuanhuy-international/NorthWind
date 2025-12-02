using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace NorthWind.Infrastructure.Persistence.Entities;

[Keyless]
public partial class Quarterly_Order
{
    [StringLength(5)]
    public string? CustomerID { get; set; }

    [StringLength(40)]
    public string? CompanyName { get; set; }

    [StringLength(15)]
    public string? City { get; set; }

    [StringLength(15)]
    public string? Country { get; set; }
}