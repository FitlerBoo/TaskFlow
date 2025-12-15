using MediatR;

namespace TaskFlow.Application.Users.Commands
{
    public record PingCommand(string Message) : IRequest<string>;
}
