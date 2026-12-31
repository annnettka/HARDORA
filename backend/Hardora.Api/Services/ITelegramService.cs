using System.Threading;
using System.Threading.Tasks;
using Hardora.Api.Models;

namespace Hardora.Api.Services
{
    public interface ITelegramService
    {
        Task SendNewOrderAsync(Order order, CancellationToken cancellationToken = default);
    }
}