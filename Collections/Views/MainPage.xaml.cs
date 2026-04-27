using Collections.Models;
using Collections.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Collections.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly StorageService _storage;
        public ObservableCollection<Collection> CollectionsList { get; set; } = new();

        public ICommand AddCollectionCommand { get; }
        public ICommand OpenCollectionCommand { get; }
        public ICommand DeleteCollectionCommand { get; }
        public ICommand RenameCollectionCommand { get; }

        public MainPage()
        {
            InitializeComponent();
            _storage = new StorageService();

            AddCollectionCommand = new Command(async () => await AddCollection());
            OpenCollectionCommand = new Command<Collection>(async c => await OpenCollection(c));
            DeleteCollectionCommand = new Command<Collection>(async c => await DeleteCollection(c));
            RenameCollectionCommand = new Command<Collection>(async c => await RenameCollection(c));

            CollectionsListView.ItemsSource = CollectionsList;
            BindingContext = this;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadCollections();
        }

        private void LoadCollections()
        {
            CollectionsList.Clear();
            var cols = _storage.LoadAllCollections();
            foreach (var col in cols)
            {
                col.Items = _storage.LoadItems(col.Id);
                CollectionsList.Add(col);
            }
            UpdateStats();
        }

        private void UpdateStats()
        {
            TotalCollectionsLabel.Text = CollectionsList.Count.ToString();
            TotalItemsLabel.Text = CollectionsList.Sum(c => c.TotalItems).ToString();
            var totalVal = CollectionsList.Sum(c => c.TotalValue);
            TotalValueLabel.Text = $"{totalVal:N2} zł";
        }

        private async Task AddCollection()
        {
            var name = await DisplayPromptAsync("Nowa kolekcja", "Podaj nazwę kolekcji:", placeholder: "np. Gry na PS5");
            if (string.IsNullOrWhiteSpace(name)) return;

            var col = new Collection { Name = name.Trim() };
            CollectionsList.Add(col);
            _storage.SaveCollectionIndex(CollectionsList.ToList());
            _storage.SaveItems(col.Id, col.Items);
            UpdateStats();
        }

        private async Task OpenCollection(Collection collection)
        {
            await Navigation.PushAsync(new CollectionPage(collection, _storage));
        }

        private async Task DeleteCollection(Collection collection)
        {
            bool confirm = await DisplayAlert("Usuń kolekcję",
                $"Czy na pewno chcesz usunąć kolekcję \"{collection.Name}\"?\nWszystkie przedmioty zostaną usunięte.",
                "Usuń", "Anuluj");
            if (!confirm) return;

            _storage.DeleteCollection(collection.Id);
            CollectionsList.Remove(collection);
            _storage.SaveCollectionIndex(CollectionsList.ToList());
            UpdateStats();
        }

        private async Task RenameCollection(Collection collection)
        {
            var newName = await DisplayPromptAsync("Zmień nazwę", "Nowa nazwa kolekcji:",
                initialValue: collection.Name);
            if (string.IsNullOrWhiteSpace(newName)) return;

            collection.Name = newName.Trim();
            _storage.SaveCollectionIndex(CollectionsList.ToList());

            // Odśwież listę
            var idx = CollectionsList.IndexOf(collection);
            CollectionsList.Remove(collection);
            CollectionsList.Insert(idx, collection);
            UpdateStats();
        }
    }
}