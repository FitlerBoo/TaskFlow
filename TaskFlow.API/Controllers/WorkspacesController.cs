using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Workspaces.Commands.DeleteWorkspace;
using TaskFlow.Application.Workspaces.Commands.UpdateWorkspace;

namespace TaskFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkspacesController(IMediator mediator) : Controller
    {
        private readonly IMediator _mediator = mediator;

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWorkspace(
            Guid id,
            UpdateWorkspaceCommand command)
        {
            if (id != command.WorkspaceId)
                return BadRequest("ID в пути не совпадает с ID в теле запроса");

            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkspace(Guid id)
        {
            await _mediator.Send(new DeleteWorkspaceCommand(id));
            return NoContent();
        }

        //[HttpGet("{id}")]
        //public ActionResult GetWorkspace(
        //    Guid id,
        //    GetWorkspaceById)
        //{
        //    //_mediator.
        //    return View();
        //}
    }
}
