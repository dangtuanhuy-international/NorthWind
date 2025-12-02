using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NorthWind.Application.Common.Models;
using NorthWind.Application.Features.Customers.Commands.CreateCustomer;
using NorthWind.Application.Features.Customers.Commands.DeleteCustomer;
using NorthWind.Application.Features.Customers.Commands.DeleteCustomers;
using NorthWind.Application.Features.Customers.Commands.UpdateCustomer;
using NorthWind.Application.Features.Customers.Queries.GetCustomers;
using NorthWind.Application.Features.Customers.Queries.GetCustomersPaged;
using NorthWind.Infrastructure.Persistence.Repositories;

namespace NorthWind.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            ApiResult<IReadOnlyList<CustomerDto>> result =
                await _mediator.Send(new GetCustomersQuery());

            if (!result.Succeeded)
                return BadRequest(result); 

            return Ok(result);
        }

        // GET: api/customers/paged?pageIndex=1&pageSize=10&search=abc
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] GetCustomersPagedQuery query)
        {
            ApiResult<PagedResult<CustomerDto>> result =
                await _mediator.Send(query);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }

        // POST: api/customers
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerCommand command)
        {
            ApiResult<CustomerDto> result = await _mediator.Send(command);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }

        // PUT: api/customers/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateCustomerCommand command)
        {
            command.CustomerId = id;

            ApiResult<CustomerDto> result = await _mediator.Send(command);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }

        // DELETE: api/customers/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var command = new DeleteCustomerCommand { CustomerId = id };

            ApiResult<bool> result = await _mediator.Send(command);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }

        // POST: api/customers/delete-many
        [HttpPost("delete-many")]
        public async Task<IActionResult> DeleteMany([FromBody] DeleteCustomersCommand command)
        {
            ApiResult<int> result = await _mediator.Send(command);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
