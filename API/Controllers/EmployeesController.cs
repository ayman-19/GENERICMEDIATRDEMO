using APPLICATION;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _mediator.Send(new GetAllQuery<Employee>()));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id) =>
        Ok(await _mediator.Send(new GetByIdQuery<Employee>(id)));

    [HttpPost]
    public async Task<IActionResult> Create(Employee employee) =>
        Ok(await _mediator.Send(new CreateCommand<Employee>(employee)));

    [HttpPut]
    public async Task<IActionResult> Update(Employee employee)
    {
        await _mediator.Send(new UpdateCommand<Employee>(employee));
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteCommand<Employee>(id));
        return NoContent();
    }
}
