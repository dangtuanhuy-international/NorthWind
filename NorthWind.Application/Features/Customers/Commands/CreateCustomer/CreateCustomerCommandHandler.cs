using MediatR;
using NorthWind.Application.Common.Interfaces;
using NorthWind.Application.Common.Models;
using NorthWind.Application.Features.Customers.Queries.GetCustomers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Features.Customers.Commands.CreateCustomer
{
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, ApiResult<CustomerDto>>
    {
        private readonly ICustomerService _customerService;

        public CreateCustomerCommandHandler(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<ApiResult<CustomerDto>> Handle(
            CreateCustomerCommand request,
            CancellationToken cancellationToken)
        {
            var dto = await _customerService.CreateAsync(request, cancellationToken);
            return ApiResult<CustomerDto>.Success(dto, "Customer created");
        }
    }
}
