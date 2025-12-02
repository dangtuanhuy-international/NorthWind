using MediatR;
using NorthWind.Application.Common.Interfaces;
using NorthWind.Application.Common.Models;
using NorthWind.Application.Features.Customers.Queries.GetCustomers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Features.Customers.Commands.UpdateCustomer
{
    public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, ApiResult<CustomerDto>>
    {
        private readonly ICustomerService _customerService;

        public UpdateCustomerCommandHandler(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<ApiResult<CustomerDto>> Handle(
            UpdateCustomerCommand request,
            CancellationToken cancellationToken)
        {
            var dto = await _customerService.UpdateAsync(request, cancellationToken);

            if (dto == null)
                return ApiResult<CustomerDto>.Failure(new[] { "Customer not found" });

            return ApiResult<CustomerDto>.Success(dto, "Customer updated");
        }
    }
}
