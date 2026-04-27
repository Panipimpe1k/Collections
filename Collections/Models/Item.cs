namespace Collections.Models
{
    // Stan fizyczny przedmiotu
    public enum ItemCondition
    {
        Idealny,
        Sredni,
        Zly
    }

    // Status handlowy
    public enum ItemStatus
    {
        Posiadam,
        NaSprzedaz,
        Sprzedany,
        ChceKupic
    }

    public class Item
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        public decimal Price { get; set; } = 0;
        public ItemCondition Condition { get; set; } = ItemCondition.Idealny;
        public ItemStatus Status { get; set; } = ItemStatus.Posiadam;
        public int Rating { get; set; } = 5;
        public string Comment { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;

        public string Serialize()
        {
            return $"{Id}|{EscapeField(Name)}|{Quantity}|{Price.ToString(System.Globalization.CultureInfo.InvariantCulture)}|{(int)Condition}|{(int)Status}|{Rating}|{EscapeField(Comment)}|{EscapeField(ImagePath)}";
        }

        public static Item Deserialize(string line)
        {
            var parts = line.Split('|');
            if (parts.Length < 9) return null;

            return new Item
            {
                Id = parts[0],
                Name = UnescapeField(parts[1]),
                Quantity = int.TryParse(parts[2], out int q) ? q : 1,
                Price = decimal.TryParse(parts[3], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal p) ? p : 0,
                Condition = Enum.TryParse<ItemCondition>(parts[4], out var c) ? c : ItemCondition.Idealny,
                Status = Enum.TryParse<ItemStatus>(parts[5], out var s) ? s : ItemStatus.Posiadam,
                Rating = int.TryParse(parts[6], out int r) ? r : 5,
                Comment = UnescapeField(parts[7]),
                ImagePath = UnescapeField(parts[8])
            };
        }

        private static string EscapeField(string value) =>
            value?.Replace("\\", "\\\\").Replace("|", "\\|").Replace("\n", "\\n") ?? string.Empty;

        private static string UnescapeField(string value) =>
            value?.Replace("\\n", "\n").Replace("\\|", "|").Replace("\\\\", "\\") ?? string.Empty;
    }
}