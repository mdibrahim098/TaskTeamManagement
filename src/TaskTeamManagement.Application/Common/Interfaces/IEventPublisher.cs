using System.Threading.Tasks;

namespace TaskTeamManagement.Application.Messaging
{
    public interface IEventPublisher
    {
        Task PublishAsync(string queue, object payload);
    }
}
