namespace Collections
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Views.MainPage())
            {
                BarBackgroundColor = Color.FromArgb("#FFFFFF"),
                BarTextColor = Color.FromArgb("#2C3E50")
            };
        }
    }
}