using System.Net;
using System.Net.Http.Json;
using System.Text;
using CompZona.Api.Models;
using CompZona.Api.Options;
using Microsoft.Extensions.Options;

namespace CompZona.Api.Services
{
    public class TelegramService : ITelegramService
    {
        private readonly HttpClient _httpClient;
        private readonly TelegramOptions _options;
        private readonly ILogger<TelegramService> _logger;

        public TelegramService(
            HttpClient httpClient,
            IOptions<TelegramOptions> options,
            ILogger<TelegramService> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
        }

        public async Task SendNewOrderAsync(Order order, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_options.BotToken) || string.IsNullOrWhiteSpace(_options.ChatId))
            {
                throw new InvalidOperationException("Order notifications are disabled.");
            }

            var url = $"https://api.telegram.org/bot{_options.BotToken}/sendMessage";
            var text = BuildOrderMessage(order);

            var payload = new
            {
                chat_id = _options.ChatId,
                text,
                parse_mode = "HTML"
            };

            using var response = await _httpClient.PostAsJsonAsync(url, payload, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Telegram send failed with status {StatusCode}.", response.StatusCode);
                response.EnsureSuccessStatusCode();
            }
        }

        private static string BuildOrderMessage(Order order)
        {
            var sb = new StringBuilder();

            var rawComment = order.Delivery?.Comment ?? string.Empty;
            var creditInfo = ExtractCreditInfo(rawComment, out var cleanComment);

            sb.AppendLine("<b>🛒 НОВЕ ЗАМОВЛЕННЯ</b>");
            sb.AppendLine();

            sb.AppendLine($"<b>№ замовлення:</b> {order.Id}");
            sb.AppendLine($"<b>Дата:</b> {order.Date:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"<b>Статус:</b> {Esc(order.Status)}");
            sb.AppendLine();

            sb.AppendLine("<b>👤 Покупець</b>");
            sb.AppendLine($"Ім’я: {Esc(order.Customer?.Name)}");
            sb.AppendLine($"Телефон: {Esc(order.Customer?.Phone)}");
            sb.AppendLine($"Email: {Esc(order.Customer?.Email)}");
            sb.AppendLine();

            sb.AppendLine("<b>🚚 Доставка</b>");
            sb.AppendLine($"Служба: {Esc(order.Delivery?.Service)}");
            sb.AppendLine($"Місто: {Esc(order.Delivery?.City)}");
            sb.AppendLine($"Адреса: {Esc(order.Delivery?.Address)}");

            if (!string.IsNullOrWhiteSpace(order.Delivery?.Tracking))
                sb.AppendLine($"ТТН: {Esc(order.Delivery?.Tracking)}");

            if (!string.IsNullOrWhiteSpace(cleanComment))
                sb.AppendLine($"Коментар: {Esc(cleanComment)}");

            sb.AppendLine();

            if (creditInfo.Enabled)
            {
                sb.AppendLine("<b>💳 Кредит / Оплата частинами</b>");
                sb.AppendLine("Тип: Так");
                sb.AppendLine($"Сервіс: {Esc(creditInfo.ProviderTitle)}");
                sb.AppendLine($"Програма: {Esc(creditInfo.ProgramTitle)}");
                sb.AppendLine($"Місяців: {Esc(creditInfo.Months)}");
                sb.AppendLine($"Платіж / міс: <b>{Esc(creditInfo.MonthlyPayment)} грн</b>");
                sb.AppendLine();
            }

            sb.AppendLine("<b>📦 Товари</b>");

            if (order.Items != null && order.Items.Count > 0)
            {
                int i = 1;

                foreach (var item in order.Items)
                {
                    var qty = item.Qty <= 0 ? 1 : item.Qty;
                    var lineTotal = item.Price * qty;

                    sb.AppendLine($"{i}. {Esc(item.Title)}");
                    if (!string.IsNullOrWhiteSpace(item.Sku))
                        sb.AppendLine($"SKU: {Esc(item.Sku)}");

                    sb.AppendLine($"Кількість: {qty}");
                    sb.AppendLine($"Ціна: {item.Price:0.##} грн");
                    sb.AppendLine($"Сума: <b>{lineTotal:0.##} грн</b>");
                    sb.AppendLine();

                    i++;
                }
            }
            else
            {
                sb.AppendLine("Товари відсутні");
                sb.AppendLine();
            }

            sb.AppendLine($"<b>💰 Загальна сума: {order.Total:0.##} грн</b>");

            return sb.ToString();
        }

        private static CreditInfo ExtractCreditInfo(string raw, out string cleanComment)
        {
            cleanComment = raw ?? string.Empty;

            if (string.IsNullOrWhiteSpace(raw) || !raw.Contains("[CREDIT]") || !raw.Contains("[/CREDIT]"))
            {
                return new CreditInfo();
            }

            var start = raw.IndexOf("[CREDIT]", StringComparison.OrdinalIgnoreCase);
            var end = raw.IndexOf("[/CREDIT]", StringComparison.OrdinalIgnoreCase);

            if (start < 0 || end <= start)
            {
                return new CreditInfo();
            }

            var block = raw.Substring(start + "[CREDIT]".Length, end - (start + "[CREDIT]".Length));
            cleanComment = (raw.Remove(start, end + "[/CREDIT]".Length - start))
                .Replace("||", "|")
                .Trim(' ', '|');

            var info = new CreditInfo
            {
                Enabled = true
            };

            var parts = block
                .Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var part in parts)
            {
                var kv = part.Split(':', 2, StringSplitOptions.TrimEntries);
                if (kv.Length != 2) continue;

                var key = kv[0].Trim();
                var value = kv[1].Trim();

                if (key.Equals("Провайдер", StringComparison.OrdinalIgnoreCase))
                {
                    info.Provider = value;
                }
                else if (key.Equals("Програма", StringComparison.OrdinalIgnoreCase))
                {
                    info.Program = value;
                }
                else if (key.Equals("Місяців", StringComparison.OrdinalIgnoreCase))
                {
                    info.Months = value;
                }
                else if (key.Equals("Платіж_в_місяць", StringComparison.OrdinalIgnoreCase))
                {
                    info.MonthlyPayment = value;
                }
            }

            info.ProviderTitle = info.Provider switch
            {
                "monobank" => "Monobank",
                "privatbank" => "ПриватБанк",
                "abank" => "А-Банк",
                _ => info.Provider
            };

            info.ProgramTitle = info.Program switch
            {
                "installments" => "Оплата частинами",
                "credit" => "Кредит",
                _ => info.Program
            };

            return info;
        }

        private static string Esc(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "-";

            return WebUtility.HtmlEncode(value);
        }

        private sealed class CreditInfo
        {
            public bool Enabled { get; set; }
            public string Provider { get; set; } = "";
            public string ProviderTitle { get; set; } = "";
            public string Program { get; set; } = "";
            public string ProgramTitle { get; set; } = "";
            public string Months { get; set; } = "";
            public string MonthlyPayment { get; set; } = "";
        }
    }
}
