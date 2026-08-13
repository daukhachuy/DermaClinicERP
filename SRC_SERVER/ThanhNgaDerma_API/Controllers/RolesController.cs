using MediatR;
using Microsoft.AspNetCore.Mvc;
using ThanhNgaDerma_Application.Features.Roles.ChangeStatus;
using ThanhNgaDerma_Application.Features.Roles.Create;
using ThanhNgaDerma_Application.Features.Roles.Delete;
using ThanhNgaDerma_Application.Features.Roles.GetById;
using ThanhNgaDerma_Application.Features.Roles.Update;

namespace ThanhNgaDerma_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : Controller
    {
        private readonly ISender _sender;

        public RolesController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateRoleCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                command,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                result);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id,CancellationToken cancellationToken)
        {
            var query = new GetRoleByIdQuery(id);

            var result = await _sender.Send(
                query,
                cancellationToken);

            return Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id,[FromBody] UpdateRoleCommand command,
        CancellationToken cancellationToken)
        {
            command.Id = id;

            var result = await _sender.Send(
                command,
                cancellationToken);

            return Ok(result);
        }

        [HttpPatch("{id:long}/status")]
        public async Task<IActionResult> ChangeStatus(long id,[FromBody] ChangeRoleStatusCommand command,CancellationToken cancellationToken)
        {
            command.Id = id;

            var result = await _sender.Send(
                command,
                cancellationToken);

            return Ok(result);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(
    long id,
    CancellationToken cancellationToken)
        {
            var command = new DeleteRoleCommand(id);

            var result = await _sender.Send(
                command,
                cancellationToken);

            return Ok(result);
        }
    }
}
