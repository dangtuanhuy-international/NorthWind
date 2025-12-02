using AutoMapper;
using MediatR;
using NorthWind.Application.Common.Models;
using NorthWind.Application.Features.Customers.Queries.GetCustomers;
using NorthWind.Infrastructure.Persistence.Entities;
using NorthWind.Infrastructure.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Features.Customers.Queries.GetCustomersPaged
{
    public class GetCustomersPagedQueryHandler : IRequestHandler<GetCustomersPagedQuery, ApiResult<PagedResult<CustomerDto>>>
    {
        private readonly IGenericRepository<Customer> _customerRepository;
        private readonly IMapper _mapper;

        public GetCustomersPagedQueryHandler(
            IGenericRepository<Customer> customerRepository,
            IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<ApiResult<PagedResult<CustomerDto>>> Handle(
            GetCustomersPagedQuery request,
            CancellationToken cancellationToken)
        {
            var pagedEntities = await _customerRepository.PagedAsync(
                request.PageIndex,
                request.PageSize,
                predicate: c =>
                    (string.IsNullOrEmpty(request.Search) ||
                     c.CompanyName.Contains(request.Search)) &&
                    (string.IsNullOrEmpty(request.Country) ||
                     c.Country == request.Country),
                cancellationToken: cancellationToken);

            var dtoItems = _mapper.Map<IReadOnlyList<CustomerDto>>(pagedEntities.Items);

            var dtoPaged = new PagedResult<CustomerDto>
            {
                Items = dtoItems,
                TotalCount = pagedEntities.TotalCount,
                PageIndex = pagedEntities.PageIndex,
                PageSize = pagedEntities.PageSize
            };

            return ApiResult<PagedResult<CustomerDto>>.Success(dtoPaged);
        }
    }
}
