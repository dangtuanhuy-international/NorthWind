using NorthWind.Application.Features.Customers.Commands.CreateCustomer;
using NorthWind.Application.Features.Customers.Commands.UpdateCustomer;
using NorthWind.Application.Features.Customers.Queries.GetCustomers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Common.Interfaces
{
    public interface ICustomerService
    {
        Task<IReadOnlyList<CustomerDto>> GetCustomersAsync(CancellationToken cancellationToken = default);

        Task<CustomerDto> CreateAsync(CreateCustomerCommand command, CancellationToken cancellationToken = default);

        Task<CustomerDto?> UpdateAsync(UpdateCustomerCommand command, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(string customerId, CancellationToken cancellationToken = default);

        Task<int> DeleteManyAsync(IEnumerable<string> customerIds, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<CustomerDto>> CreateManyAsync(
            IEnumerable<CreateCustomerCommand> commands,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<CustomerDto>> UpdateManyAsync(
            IEnumerable<UpdateCustomerCommand> commands,
            CancellationToken cancellationToken = default);
    }
}
