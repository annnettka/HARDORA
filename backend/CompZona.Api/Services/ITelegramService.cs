using System.Threading;
using System.Threading.Tasks;
using CompZona.Api.Models;

namespace CompZona.Api.Services
{
    public interface ITelegramService
    {
        Task SendNewOrderAsync(Order order, CancellationToken cancellationToken = default);
    }
}