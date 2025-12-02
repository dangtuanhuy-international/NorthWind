using MediatR;
using NorthWind.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Features.Customers.Queries.GetCustomers
{
    public class GetCustomersQuery : IRequest<ApiResult<IReadOnlyList<CustomerDto>>> { 

    }
}
