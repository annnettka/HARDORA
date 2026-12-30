using System.Threading;
using System.Threading.Tasks;
using CompZona.Api.Models;

namespace CompZona.Api.Services
{
    public interface ITelegramChatService
    {
        Task ForwardUserMessageAsync(ChatSession session, ChatMessage message, CancellationToken ct = default);
    }
}
