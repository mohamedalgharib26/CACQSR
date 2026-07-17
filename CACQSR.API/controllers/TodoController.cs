using CACQSR.APPLACTION.modules.Todos.Commands;
using CACQSR.APPLACTION.modules.Todos.Common;
using CACQSR.APPLACTION.modules.Todos.Queries.GetAllTodos;
using CACQSR.APPLACTION.modules.Todos.Queries.GetTodoById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CACQSR.API.controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController(ISender mediator) : ControllerBase
    {
        private readonly ISender _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var data = await _mediator.Send(new GetAllTodosQuery(), cancellationToken);
            return Ok(data);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var data = await _mediator.Send(new GetTodoByIdQuery(id), cancellationToken);

            return data != null ? Ok(data) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTodoPayload command, CancellationToken cancellationToken)
        {
            var todoId = await _mediator.Send(command, cancellationToken);
            return Ok(new { id = todoId });
        }
    }
}