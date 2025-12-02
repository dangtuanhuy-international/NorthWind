using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Features.Customers.Queries.GetCustomers
{
    public class CustomerDto
    {
        public string CustomerId { get; set; } = default!;
        public string CompanyName { get; set; } = default!;
        public string? ContactName { get; set; }
        public string? Country { get; set; }
    }
}
