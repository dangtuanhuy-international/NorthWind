using AutoMapper;
using NorthWind.Application.Common.Interfaces;
using NorthWind.Application.Features.Customers.Commands.CreateCustomer;
using NorthWind.Application.Features.Customers.Commands.UpdateCustomer;
using NorthWind.Application.Features.Customers.Queries.GetCustomers;
using NorthWind.Infrastructure.Persistence.Entities;
using NorthWind.Infrastructure.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IGenericRepository<Customer> _customerRepository;
        private readonly IMapper _mapper;

        public CustomerService(IGenericRepository<Customer> customerRepository,
            IMapper mapper)
        {
            _customerRepository = customerRepository; 
            _mapper = mapper;
        }
        public async Task<IReadOnlyList<CustomerDto>> GetCustomersAsync(CancellationToken cancellationToken = default)
        {
            var customers = await _customerRepository.ListAsync(cancellationToken: cancellationToken);
            return _mapper.Map<IReadOnlyList<CustomerDto>>(customers);
        }

        public async Task<CustomerDto> CreateAsync(
            CreateCustomerCommand command,
            CancellationToken cancellationToken = default)
        {
            var entity = _mapper.Map<Customer>(command);
            await _customerRepository.AddAsync(entity, cancellationToken);
            return _mapper.Map<CustomerDto>(entity);
        }

        public async Task<IReadOnlyList<CustomerDto>> CreateManyAsync(
            IEnumerable<CreateCustomerCommand> commands,
            CancellationToken cancellationToken = default)
        {
            var entities = _mapper.Map<List<Customer>>(commands);
            await _customerRepository.AddRangeAsync(entities, cancellationToken);
            return _mapper.Map<IReadOnlyList<CustomerDto>>(entities);
        }

        public async Task<CustomerDto?> UpdateAsync(
            UpdateCustomerCommand command,
            CancellationToken cancellationToken = default)
        {
            // CustomerID là string nên mình lấy bằng predicate
            var existingList = await _customerRepository.ListAsync(
                c => c.CustomerID == command.CustomerId,
                cancellationToken: cancellationToken);

            var entity = existingList.FirstOrDefault();
            if (entity == null)
            {
                return null;
            }

            _mapper.Map(command, entity); // map field từ command lên entity
            await _customerRepository.UpdateAsync(entity, cancellationToken);

            return _mapper.Map<CustomerDto>(entity);
        }

        public async Task<IReadOnlyList<CustomerDto>> UpdateManyAsync(
            IEnumerable<UpdateCustomerCommand> commands,
            CancellationToken cancellationToken = default)
        {
            var cmdList = commands.ToList();
            var ids = cmdList.Select(c => c.CustomerId).ToList();

            var existing = await _customerRepository.ListAsync(
                c => ids.Contains(c.CustomerID),
                cancellationToken: cancellationToken);

            // Map từng command lên từng entity
            foreach (var entity in existing)
            {
                var cmd = cmdList.FirstOrDefault(c => c.CustomerId == entity.CustomerID);
                if (cmd != null)
                {
                    _mapper.Map(cmd, entity);
                }
            }

            await _customerRepository.UpdateRangeAsync(existing, cancellationToken);
            return _mapper.Map<IReadOnlyList<CustomerDto>>(existing);
        }

        public async Task<bool> DeleteAsync(
            string customerId,
            CancellationToken cancellationToken = default)
        {
            var list = await _customerRepository.ListAsync(
                c => c.CustomerID == customerId,
                cancellationToken: cancellationToken);

            var entity = list.FirstOrDefault();
            if (entity == null)
                return false;

            await _customerRepository.DeleteAsync(entity, cancellationToken);
            return true;
        }

        public async Task<int> DeleteManyAsync(
            IEnumerable<string> customerIds,
            CancellationToken cancellationToken = default)
        {
            var ids = customerIds.ToList();

            var existing = await _customerRepository.ListAsync(
                c => ids.Contains(c.CustomerID),
                cancellationToken: cancellationToken);

            var count = existing.Count;
            if (count == 0) return 0;

            await _customerRepository.DeleteRangeAsync(existing, cancellationToken);
            return count;
        }
    }
}
