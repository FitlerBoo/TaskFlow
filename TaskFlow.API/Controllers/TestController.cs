using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Infrastructure.Data;
using TaskFlow.Application;
using AutoMapper;
using MediatR;
using TaskFlow.Application.Users.Commands;

namespace TaskFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController(IMediator mediator) : ControllerBase
    {
        IMediator _mediator = mediator;

        [HttpGet("hello")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public IActionResult GetHello()
            => Ok(new
            {
                Message = "TaskFlow is working",
                Timestamp = DateTime.UtcNow,
                Version = "1.0"
            });

        [HttpGet("users")]
        [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
        public IActionResult GetUsers()
        {
            var users = new[]
            {
                new { Id = 1, Name = "John Doe", Email = "john@taskflow.com", Role = "Admin" },
                new { Id = 2, Name = "Jane Smith", Email = "jane@taskflow.com", Role = "Manager" },
                new { Id = 3, Name = "Bob Johnson", Email = "bob@taskflow.com", Role = "Developer" }
            };

            return Ok(users);
        }

        [HttpGet("dbcheck")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public async Task<IActionResult> CheckDatabaseAsync(ApplicationDbContext context)
        {
            try
            {
                if (!await context.Database.CanConnectAsync())
                {
                    return Problem("Cannot connect to database");
                }

                var usersCount = await context.Users.CountAsync();
                var dbName = context.Database.GetDbConnection().Database;

                return Ok(new
                {
                    Message = "Healthy",
                    Database = dbName,
                    UsersCount = usersCount,
                    Timestamp = DateTime.Now,
                    Connection = "Postgres via Docker"
                });
            }
            catch (Exception ex)
            {
                return Problem($"Database error: {ex.Message}");
            }
        }

        [HttpGet("assembly")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public IActionResult GetAssablyInfo()
        {
            var assebly = typeof(DependencyInjection).Assembly;

            return Ok(new
            {
                AssemblyName = assebly.GetName().Name,
                Location = assebly.Location,
                Fullname = assebly.FullName,
                TypesCount = assebly.GetTypes().Length,
                HandlerTypes = assebly
                .GetTypes()
                .Count(t => t.Name.EndsWith("Handler")),
                ProfileTypes = assebly
                .GetTypes()
                .Count(t => typeof(Profile).IsAssignableFrom(t))
            });
        }

        [HttpGet("ping/{message}")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<ActionResult<string>> Ping(string Message)
        {
            var message = await _mediator.Send(new PingCommand(Message));
            return Ok(message);
        }
    }
    
}
