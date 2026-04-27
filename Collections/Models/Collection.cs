namespace Collections.Models
{
    public class Collection
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public List<Item> Items { get; set; } = new List<Item>();

        public int TotalItems => Items.Sum(i => i.Quantity);
        public int SoldItems => Items.Where(i => i.Status == ItemStatus.Sprzedany).Sum(i => i.Quantity);
        public int ForSaleItems => Items.Where(i => i.Status == ItemStatus.NaSprzedaz).Sum(i => i.Quantity);
        public decimal TotalValue => Items.Where(i => i.Status != ItemStatus.Sprzedany).Sum(i => i.Price * i.Quantity);
    }
}