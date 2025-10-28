using APPLICATION;
using APPLICATION.Features.Lookup.Create;
using APPLICATION.Features.Lookup.Delete;
using APPLICATION.Features.Lookup.Get;
using APPLICATION.Features.Lookup.Update;
using APPLICATION.Models.Employees;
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

    //[HttpGet]
    //public async Task<IActionResult> GetAll() =>
    //    Ok(await _mediator.Send(new GetAllQuery<Employee>()));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id) =>
        Ok(await _mediator.Send(new GetEntityByIdQuery<Employee, EmployeeModel>(id)));

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeModel model) =>
        Ok(await _mediator.Send(new CreateEntityCommand<Employee, EmployeeModel>(model)));

    [HttpPut]
    public async Task<IActionResult> Update(EmployeeModel employee) =>
        Ok(await _mediator.Send(new UpdateEntityCommand<Employee, EmployeeModel>(employee)));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteEntityByIdCommand<Employee, EmployeeModel>(id));
        return NoContent();
    }
}
