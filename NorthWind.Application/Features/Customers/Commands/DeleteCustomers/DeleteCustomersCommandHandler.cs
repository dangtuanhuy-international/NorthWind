using MediatR;
using NorthWind.Application.Common.Interfaces;
using NorthWind.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Features.Customers.Commands.DeleteCustomers
{
    public class DeleteCustomersCommandHandler : IRequestHandler<DeleteCustomersCommand, ApiResult<int>>
    { 
        private readonly ICustomerService _customerService;

        public DeleteCustomersCommandHandler(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<ApiResult<int>> Handle(
            DeleteCustomersCommand request,
            CancellationToken cancellationToken)
        {
            var count = await _customerService.DeleteManyAsync(request.CustomerIds, cancellationToken);

            return ApiResult<int>.Success(count, $"Deleted {count} customers");
        }
    }
}
