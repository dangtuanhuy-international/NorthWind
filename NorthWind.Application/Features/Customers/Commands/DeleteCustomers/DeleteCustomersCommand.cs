using MediatR;
using NorthWind.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Features.Customers.Commands.DeleteCustomers
{
    public class DeleteCustomersCommand : IRequest<ApiResult<int>>
    {
        public List<string> CustomerIds { get; set; } = new();
    }
}
