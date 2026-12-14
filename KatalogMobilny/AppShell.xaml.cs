namespace KatalogMobilny
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(NewProduktPage), typeof(NewProduktPage));
            Routing.RegisterRoute(nameof(ProduktListPage), typeof(ProduktListPage));
        }
    }
}
