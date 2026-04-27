using Collections.Models;
using Collections.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Collections.Views
{
    public partial class CollectionPage : ContentPage
    {
        private readonly Collection _collection;
        private readonly StorageService _storage;
        public ObservableCollection<Item> ItemsList { get; set; } = new();

        public ICommand AddItemCommand { get; }
        public ICommand OpenItemCommand { get; }
        public ICommand DeleteItemCommand { get; }

        public CollectionPage(Collection collection, StorageService storage)
        {
            InitializeComponent();
            _collection = collection;
            _storage = storage;

            PageTitleLabel.Text = collection.Name;
            Title = collection.Name;

            AddItemCommand = new Command(async () => await AddItem());
            OpenItemCommand = new Command<Item>(async item => await OpenItem(item));
            DeleteItemCommand = new Command<Item>(async item => await DeleteItem(item));

            BindingContext = this;
            ItemsListView.ItemsSource = ItemsList;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            RefreshItems();
        }

        private void RefreshItems()
        {
            ItemsList.Clear();

            // Sprzedane na koniec
            var sorted = _collection.Items
                .OrderBy(i => i.Status == ItemStatus.Sprzedany ? 1 : 0)
                .ThenBy(i => i.Name)
                .ToList();

            foreach (var item in sorted)
                ItemsList.Add(item);

            UpdateStats();
        }

        private void UpdateStats()
        {
            StatTotal.Text = _collection.TotalItems.ToString();
            StatSold.Text = _collection.SoldItems.ToString();
            StatForSale.Text = _collection.ForSaleItems.ToString();
            StatValue.Text = $"{_collection.TotalValue:N2} zł";
        }

        private async Task AddItem()
        {
            var name = await DisplayPromptAsync("Nowy przedmiot", "Podaj nazwę przedmiotu:", placeholder: "np. The Witcher 3");
            if (string.IsNullOrWhiteSpace(name)) return;

            // Sprawdź czy już istnieje taki element
            var existing = _collection.Items.FirstOrDefault(i =>
                i.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                bool addAnyway = await DisplayAlert("Uwaga!",
                    $"Przedmiot \"{name.Trim()}\" już istnieje w kolekcji.\nCzy na pewno chcesz dodać go ponownie?",
                    "Dodaj", "Anuluj");
                if (!addAnyway) return;
            }

            var newItem = new Item { Name = name.Trim() };
            _collection.Items.Add(newItem);
            _storage.SaveItems(_collection.Id, _collection.Items);
            RefreshItems();
        }

        private async Task OpenItem(Item item)
        {
            await Navigation.PushAsync(new ItemDetailPage(item, _collection, _storage));
        }

        private async Task DeleteItem(Item item)
        {
            bool confirm = await DisplayAlert("Usuń przedmiot",
                $"Czy na pewno chcesz usunąć \"{item.Name}\"?",
                "Usuń", "Anuluj");
            if (!confirm) return;

            _collection.Items.Remove(item);
            _storage.SaveItems(_collection.Id, _collection.Items);
            RefreshItems();
        }
    }
}