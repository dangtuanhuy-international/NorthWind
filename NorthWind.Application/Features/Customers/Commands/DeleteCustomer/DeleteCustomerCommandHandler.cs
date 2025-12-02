using MediatR;
using NorthWind.Application.Common.Interfaces;
using NorthWind.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Features.Customers.Commands.DeleteCustomer
{
    public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, ApiResult<bool>>
    {
        private readonly ICustomerService _customerService;

        public DeleteCustomerCommandHandler(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<ApiResult<bool>> Handle(
            DeleteCustomerCommand request,
            CancellationToken cancellationToken)
        {
            var ok = await _customerService.DeleteAsync(request.CustomerId, cancellationToken);

            if (!ok)
                return ApiResult<bool>.Failure(new[] { "Customer not found" });

            return ApiResult<bool>.Success(true, "Customer deleted");
        }
    }
}
