using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskTeamManagement.Application.Auth.Queries;
using TaskTeamManagement.Application.DTOs;

namespace TaskTeamManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
        {
            var res = await _mediator.Send(new LoginQuery(request));
            return Ok(res);
        }
    }
}
