using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CACQSR.APPLACTION.modules.Users.Commands;
using CACQSR.APPLACTION.modules.Users.Common;
using CACQSR.APPLACTION.modules.Users.Queries.GetAllUsers;
using CACQSR.APPLACTION.modules.Users.Queries.GetUserBYId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CACQSR.API.controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserPayload command, CancellationToken cxt)
        {
            var data = await _mediator.Send(new CreateUserCommand(command), cxt);
            return Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers(CancellationToken cxt)
        {
            var data = await _mediator.Send(new GetAllUsersQuery(), cxt);
            return data is not null ? Ok(data) : NotFound();
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetUserById(Guid id, CancellationToken cxt)
        {
            var data = await _mediator.Send(new GetUserByIdQuery(id), cxt);
            return data is not null ? Ok(data) : NotFound();
        }
    }
}