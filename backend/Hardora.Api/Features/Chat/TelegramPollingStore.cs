using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using Hardora.Api.Options;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Hardora.Api.Features.Chat;

public sealed class TelegramPollingStore
{
    private readonly string connectionString;
    private readonly long botId;
    private readonly long supportChatId;
    private readonly long lockKey;

    public TelegramPollingStore(string connectionString, IOptions<TelegramChatOptions> options)
    {
        var token = options.Value.BotToken;
        var colon = token.IndexOf(':');
        if (colon <= 0 || !long.TryParse(token[..colon], out botId) || botId <= 0 || options.Value.SupportChatId == 0)
            throw new InvalidOperationException("Telegram polling requires a bot identity and support chat.");
        supportChatId = options.Value.SupportChatId;
        // Protocol identity is immutable across deployments; changing it permits concurrent pollers.
        lockKey = BinaryPrimitives.ReadInt64LittleEndian(SHA256.HashData(Encoding.UTF8.GetBytes($"CompZona.TelegramPolling.v1:{botId}")));
        // Never return a session lock to a pool, multiplex it, or reconnect beneath an owner.
        this.connectionString = new NpgsqlConnectionStringBuilder(connectionString)
        {
            Pooling = false, Multiplexing = false, Enlist = false, KeepAlive = 5,
            CommandTimeout = 10, ApplicationName = "Hardora.TelegramPolling", IncludeErrorDetail = false
        }.ConnectionString;
    }

    public async Task<TelegramPollingSession?> TryAcquireAsync(CancellationToken ct)
    {
        var connection = new NpgsqlConnection(connectionString);
        try
        {
            await connection.OpenAsync(ct);
            await using var command = new NpgsqlCommand("SELECT pg_try_advisory_lock(@key)", connection);
            command.Parameters.AddWithValue("key", lockKey);
            if (await command.ExecuteScalarAsync(ct) is not true)
            {
                await connection.DisposeAsync();
                return null;
            }

            var owner = new TelegramPollingSession(connection, lockKey, botId, supportChatId);
            try
            {
                await owner.InitializeAsync(ct);
                return owner;
            }
            catch
            {
                await owner.DisposeAsync();
                throw;
            }
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
