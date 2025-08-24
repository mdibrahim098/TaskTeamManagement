using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTeamManagement.Application.DTOs;
using TaskTeamManagement.Application.Teams.Commands;
using TaskTeamManagement.Application.Teams.Queries;

namespace TaskTeamManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class TeamsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TeamsController(IMediator mediator) { _mediator = mediator; }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get() => Ok(await _mediator.Send(new GetTeamsQuery()));

        [HttpPost]
        public async Task<IActionResult> Create(CreateTeamRequest request)
        {
            var team = await _mediator.Send(new CreateTeamCommand(request));
            return CreatedAtAction(nameof(Get), new { id = team.Id }, team);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateTeamRequest request)
        {
            var team = await _mediator.Send(new UpdateTeamCommand(id, request));
            return Ok(team);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _mediator.Send(new DeleteTeamCommand(id));
            return ok ? NoContent() : NotFound();
        }
    }
}
