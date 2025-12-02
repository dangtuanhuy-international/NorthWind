using MediatR;
using NorthWind.Application.Common.Models;
using NorthWind.Application.Features.Customers.Queries.GetCustomers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Features.Customers.Commands.CreateCustomer
{
    public class CreateCustomerCommand : IRequest<ApiResult<CustomerDto>>
    {
        public string CustomerId { get; set; } = default!;
        public string CompanyName { get; set; } = default!;
        public string? ContactName { get; set; }
        public string? ContactTitle { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
    }
}
