using MediatR;

namespace Application.Commands
{
    public class CreateTodoCommand : IRequest<Guid>
    {
        public string Title { get; set; } = string.Empty;
    }
}