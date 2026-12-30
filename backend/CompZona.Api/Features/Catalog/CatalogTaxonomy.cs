namespace CompZona.Api.Features.Catalog;

internal static class CatalogTaxonomy
{
    private static readonly (string Label, string Slot)[] Parts =
    [
        ("Відеокарти", "gpu"), ("Процесори", "cpu"), ("Материнські плати", "mobo"),
        ("Оперативна пам'ять", "ram"), ("SSD накопичувачі", "ssd"), ("Жорсткі диски", "hdd"),
        ("Блоки живлення", "psu"), ("Корпуси", "case"), ("Кулери", "cooler"), ("Вентилятори", "fan")
    ];

    public static IReadOnlyList<string> Systems { get; } = ["Всі ПК", "Ігрові ПК", "Офісні ПК", "Неттопи", "Моноблоки"];
    public static IReadOnlyList<string> PartLabels { get; } = Parts.Select(part => part.Label).ToArray();
    public static IReadOnlyList<string> Peripherals { get; } =
    [
        "Монітори", "Миші", "Клавіатури", "Комплекти", "Гарнітури", "Акустика",
        "Веб-камери", "Мережеве обладнання", "Фільтри живлення", "Перехідники та кабелі", "Різне", "Вся периферія"
    ];

    public static object Metadata { get; } = new
    {
        categories = new { pc = Systems, parts = PartLabels, peripherals = Peripherals },
        brands = new[] { "ASUS", "MSI", "Gigabyte", "ASRock", "Intel", "AMD", "NVIDIA", "AOC", "LG", "Samsung", "Dell", "Philips" },
        tags = new[] { "Ігровий ПК", "Офіс", "Комп'ютер", "Оплата частинами", "Акція" }
    };

    public static string? PartSlot(string? value)
    {
        var key = value?.Trim();
        if (string.Equals(key, "motherboard", StringComparison.OrdinalIgnoreCase))
            return "mobo";
        return Parts.FirstOrDefault(part =>
            string.Equals(key, part.Label, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(key, part.Slot, StringComparison.OrdinalIgnoreCase)).Slot;
    }

    public static string[] PartKinds(string value)
    {
        var slot = PartSlot(value);
        if (slot is null)
            return [value];
        var label = Parts.First(part => part.Slot == slot).Label;
        return slot == "mobo" ? [label, slot, "motherboard"] : [label, slot];
    }

    public static string InferType(string? partKind, string? peripheralKind, IReadOnlyList<string> categories)
    {
        if (!string.IsNullOrWhiteSpace(partKind)) return "part";
        if (!string.IsNullOrWhiteSpace(peripheralKind)) return "peripheral";
        if (categories.Any(category => PartLabels.Contains(category, StringComparer.OrdinalIgnoreCase))) return "part";
        return categories.Any(category => Peripherals.Contains(category, StringComparer.OrdinalIgnoreCase)) ? "peripheral" : "pc";
    }

    public static string? SystemCategory(string value) => value switch
    {
        "allpc" => null,
        "gamepc" => "Ігрові ПК",
        "officepc" => "Офісні ПК",
        _ => Systems.Skip(1).FirstOrDefault(label => label.Equals(value, StringComparison.OrdinalIgnoreCase))
    };

    public static string? SpecificationKey(string? type, string? partKind, string? peripheralKind) => type?.Trim().ToLowerInvariant() switch
    {
        "part" => PartSlot(partKind) switch
        { "mobo" => "motherboard", "ram" => "ramPart", "ssd" => "ssdPart", "hdd" => "hddPart", "psu" => "psuPart", "case" => "casePart", "fan" => "fanPart", var other => other },
        "peripheral" => peripheralKind?.Trim() switch
        { "Монітори" => "monitor", "Миші" => "mouse", "Клавіатури" => "keyboard", "Гарнітури" => "headset", "Акустика" => "speakers", "Веб-камери" => "webcam", "Мережеве обладнання" => "network", "Перехідники та кабелі" => "cables", "Фільтри живлення" => "powerFilters", "Різне" => "misc", _ => null },
        _ => null
    };
}
