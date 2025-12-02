using MediatR;
using NorthWind.Application.Common.Models;
using NorthWind.Application.Features.Customers.Queries.GetCustomers;
using NorthWind.Infrastructure.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Features.Customers.Queries.GetCustomersPaged
{
    public class GetCustomersPagedQuery : IRequest<ApiResult<PagedResult<CustomerDto>>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public string? Country { get; set; }
    }
}
