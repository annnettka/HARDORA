using System.Threading;
using System.Threading.Tasks;
using Hardora.Api.Models;

namespace Hardora.Api.Services
{
    public interface ITelegramChatService
    {
        Task ForwardUserMessageAsync(ChatSession session, ChatMessage message, CancellationToken ct = default);
    }
}
