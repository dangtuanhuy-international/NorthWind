using AutoMapper;
using NorthWind.Application.Features.Customers.Commands.CreateCustomer;
using NorthWind.Application.Features.Customers.Commands.UpdateCustomer;
using NorthWind.Application.Features.Customers.Queries.GetCustomers;
using NorthWind.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Application.Common.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Customer, CustomerDto>().ReverseMap();

            // Create command -> Entity
            CreateMap<CreateCustomerCommand, Customer>()
                .ForMember(d => d.CustomerID, o => o.MapFrom(s => s.CustomerId));

            // Update command -> Entity (map lên entity hiện có)
            CreateMap<UpdateCustomerCommand, Customer>()
                .ForMember(d => d.CustomerID, o => o.MapFrom(s => s.CustomerId));
        }
    }
}
