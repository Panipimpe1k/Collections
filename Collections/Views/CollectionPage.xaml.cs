using Collections.Models;
using Collections.Services;

namespace Collections.Views;

public partial class CollectionPage : ContentPage
{
    private CollectionModel _collection;
    private List<CollectionModel> _allCollections;

    public CollectionPage(CollectionModel collection, List<CollectionModel> allCollections)
    {
        InitializeComponent();

        _collection = collection;
        _allCollections = allCollections;

        BindingContext = _collection;
        ItemsView.ItemsSource = _collection.Items;
    }

    private async void OnAddItem(object sender, EventArgs e)
    {
        var newItem = new CollectionItem
        {
            Name = "Nowy element",
            Quantity = 1,
            Price = 0,
            Status = ItemStatus.Idealny,
            ImagePath = ""
        };

        _collection.Items.Add(newItem);
        FileService.Save(_allCollections);

        await Navigation.PushAsync(new ItemPage(newItem, _allCollections));
    }

    private async void OnItemSelected(object sender, SelectionChangedEventArgs e)
    {
        var item = e.CurrentSelection.FirstOrDefault() as CollectionItem;

        if (item != null)
        {
            await Navigation.PushAsync(new ItemPage(item, _allCollections));
        }

        ItemsView.SelectedItem = null;
    }

    private async void OnRenameCollection(object sender, EventArgs e)
    {
        string newName = await DisplayPromptAsync("Zmiana nazwy", "Podaj nową nazwę:");

        if (!string.IsNullOrWhiteSpace(newName))
        {
            _collection.Name = newName;
            FileService.Save(_allCollections);
        }
    }

    private async void OnDeleteCollection(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Usuń", "Czy na pewno?", "Tak", "Nie");

        if (confirm)
        {
            _allCollections.Remove(_collection);
            FileService.Save(_allCollections);
            await Navigation.PopAsync();
        }
    }
}