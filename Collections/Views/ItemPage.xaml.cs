using Collections.Models;
using Collections.Services;

namespace Collections.Views;

public partial class ItemPage : ContentPage
{
    private CollectionItem _item;
    private List<CollectionModel> _allCollections;

    public ItemPage(CollectionItem item, List<CollectionModel> allCollections)
    {
        InitializeComponent();

        _item = item;
        _allCollections = allCollections;

        StatusPicker.ItemsSource = Enum.GetValues(typeof(ItemStatus));

        NameEntry.Text = _item.Name;
        QuantityEntry.Text = _item.Quantity.ToString();
        PriceEntry.Text = _item.Price.ToString();
        StatusPicker.SelectedItem = _item.Status;
        ImageEntry.Text = _item.ImagePath;
    }

    private async void OnSave(object sender, EventArgs e)
    {
        _item.Name = NameEntry.Text;
        _item.Quantity = int.TryParse(QuantityEntry.Text, out int q) ? q : 0;
        _item.Price = decimal.TryParse(PriceEntry.Text, out decimal p) ? p : 0;
        _item.Status = (ItemStatus)StatusPicker.SelectedItem;
        _item.ImagePath = ImageEntry.Text;

        FileService.Save(_allCollections);

        await Navigation.PopAsync();
    }

    private async void OnDelete(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Usuń", "Czy na pewno?", "Tak", "Nie");

        if (confirm)
        {
            foreach (var collection in _allCollections)
            {
                if (collection.Items.Contains(_item))
                {
                    collection.Items.Remove(_item);
                    break;
                }
            }

            FileService.Save(_allCollections);

            await Navigation.PopAsync();
        }
    }
}