using Collections.Models;
using Collections.Services;

namespace Collections.Views
{
    public partial class ItemDetailPage : ContentPage
    {
        private readonly Item _item;
        private readonly Collection _collection;
        private readonly StorageService _storage;

        private static readonly Color[] ConditionColors =
        {
            Color.FromArgb("#2ECC71"), // Idealny
            Color.FromArgb("#F39C12"), // Sredni
            Color.FromArgb("#E74C3C"), // Zly
        };

        private static readonly Color[] StatusColors =
        {
            Color.FromArgb("#3498DB"), // Posiadam
            Color.FromArgb("#E8721F"), // NaSprzedaz
            Color.FromArgb("#95A5A6"), // Sprzedany
            Color.FromArgb("#9B59B6"), // ChceKupic
        };

        public ItemDetailPage(Item item, Collection collection, StorageService storage)
        {
            InitializeComponent();
            _item = item;
            _collection = collection;
            _storage = storage;

            Title = item.Name;
            BindingContext = item;

            LoadItem();
        }

        private void LoadItem()
        {
            NameEntry.Text = _item.Name;
            QuantityEntry.Text = _item.Quantity.ToString();
            PriceEntry.Text = _item.Price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
            ConditionPicker.SelectedIndex = (int)_item.Condition;
            StatusPicker.SelectedIndex = (int)_item.Status;
            RatingSlider.Value = _item.Rating;
            RatingValueLabel.Text = $"{_item.Rating}/10";
            CommentEditor.Text = _item.Comment;

            if (!string.IsNullOrEmpty(_item.ImagePath) && File.Exists(_item.ImagePath))
                ItemImage.Source = ImageSource.FromFile(_item.ImagePath);

            UpdateConditionBar((int)_item.Condition);
            UpdateStatusBar((int)_item.Status);
        }

        private void OnConditionChanged(object sender, EventArgs e)
            => UpdateConditionBar(ConditionPicker.SelectedIndex);

        private void OnStatusChanged(object sender, EventArgs e)
            => UpdateStatusBar(StatusPicker.SelectedIndex);

        private void UpdateConditionBar(int index)
        {
            if (index >= 0 && index < ConditionColors.Length)
                ConditionColorBar.BackgroundColor = ConditionColors[index];
        }

        private void UpdateStatusBar(int index)
        {
            if (index >= 0 && index < StatusColors.Length)
                StatusColorBar.BackgroundColor = StatusColors[index];
        }

        private void OnRatingChanged(object sender, ValueChangedEventArgs e)
        {
            int val = (int)Math.Round(e.NewValue);
            RatingValueLabel.Text = $"{val}/10";
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                await DisplayAlert("Błąd", "Nazwa przedmiotu nie może być pusta.", "OK");
                return;
            }

            _item.Name = NameEntry.Text.Trim();
            _item.Quantity = int.TryParse(QuantityEntry.Text, out int q) ? Math.Max(1, q) : 1;
            _item.Price = decimal.TryParse(PriceEntry.Text,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal p) ? p : 0;
            _item.Condition = (ItemCondition)Math.Max(0, ConditionPicker.SelectedIndex);
            _item.Status = (ItemStatus)Math.Max(0, StatusPicker.SelectedIndex);
            _item.Rating = (int)Math.Round(RatingSlider.Value);
            _item.Comment = CommentEditor.Text ?? string.Empty;

            _storage.SaveItems(_collection.Id, _collection.Items);
            Title = _item.Name;

            await DisplayAlert("Zapisano", "Zmiany zostały zapisane.", "OK");
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Usuń przedmiot",
                $"Czy na pewno chcesz usunąć \"{_item.Name}\"?",
                "Usuń", "Anuluj");
            if (!confirm) return;

            _collection.Items.Remove(_item);
            _storage.SaveItems(_collection.Id, _collection.Items);
            await Navigation.PopAsync();
        }

        private async void OnChangeImageClicked(object sender, EventArgs e)
        {
            try
            {
                var result = await MediaPicker.Default.PickPhotoAsync();
                if (result == null) return;

                var savedPath = await _storage.SaveImageAsync(result.FullPath, _item.Id);
                if (!string.IsNullOrEmpty(savedPath))
                {
                    _item.ImagePath = savedPath;
                    ItemImage.Source = ImageSource.FromFile(savedPath);
                    BindingContext = null;
                    BindingContext = _item;
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Błąd", $"Nie udało się załadować zdjęcia: {ex.Message}", "OK");
            }
        }
    }
}