using Collections.Models;
using Collections.Services;
using System.Collections.ObjectModel;

namespace Collections.Views
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<CollectionModel> Collections { get; set; }

        public MainPage()
        {
            InitializeComponent();

            Collections = new ObservableCollection<CollectionModel>(FileService.Load());

            CollectionsView.ItemsSource = Collections;

#if DEBUG
            DisplayAlert("Ścieżka danych", FileService.GetFilePath(), "OK");
#endif

        }

        private async void OnAddCollection(object sender, EventArgs e)
        {
            string name = await DisplayPromptAsync("Nowa kolekcja", "Podaj nazwę:");

            if (!string.IsNullOrWhiteSpace(name))
            {
                Collections.Add(new CollectionModel { Name = name });
                FileService.Save(Collections.ToList());
            }
        }

        private async void OnCollectionSelected(object sender, SelectionChangedEventArgs e)
        {
            var collection = e.CurrentSelection.FirstOrDefault() as CollectionModel;

            if (collection != null)
            {
                await Navigation.PushAsync(new CollectionPage(collection, Collections.ToList()));
            }
        }
    }
}
