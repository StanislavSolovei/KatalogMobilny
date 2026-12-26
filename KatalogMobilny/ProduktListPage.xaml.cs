using System.Collections.ObjectModel;
namespace KatalogMobilny;

public partial class ProduktListPage : ContentPage
{
	private ObservableCollection<Produkt> produkty = new ObservableCollection<Produkt>
	{
		new Produkt("Procesor AMD Ryzen 5", 899, "Procesory", 4),
		new Produkt("Karta Graficzna RTX 4060", 1649, "Karty graficzne", 0),
		new Produkt("Pamięć RAM 16GB", 349, "Pamięci RAM", 12),
		new Produkt("Dysk SSD 1 TB", 349, "Dyski SSD", 7)
	};
	public ProduktListPage()
	{
		InitializeComponent();
		ProductCollectionView.ItemsSource = produkty;
		ProductCountLabel.Text = $"Produktów: {produkty.Count}";
	}

	private async void ProductSelected(object sender, SelectionChangedEventArgs e)
	{
		//if(e.CurrentSelection.FirstOrDefault() is Produkt selectedProduct)
		//{
		//	await DisplayAlertAsync("Wybrano", $"Wybrano produkt: {selectedProduct.Nazwa}", "OK");
		//}
		if(e.CurrentSelection.FirstOrDefault() is Produkt selectedProduct)
		{
			SelectedProductLabel.Text = $"Wybrano proddukt: {selectedProduct.Nazwa}";
		} else
		{
			SelectedProductLabel.Text = "Wybrany produkt: Brak";
		}
	}

    private void AddProduct(object sender, EventArgs e)
    {
		int licznik = produkty.Count + 1;
		produkty.Add(new Produkt($"Nowy produkt {licznik}", 0, "Kategoria", 0));
		RefreshCounter();
    }
	private void RefreshCounter()
	{
		ProductCountLabel.Text = $"Produktów: {produkty.Count}";
	}

    private void RemoveProduct(object sender, EventArgs e)
    {
		if(ProductCollectionView.SelectedItem is Produkt selectedProduct)
		{
            produkty.Remove(selectedProduct);
            RefreshCounter();
        }
		else
		{
			DisplayAlert("Usuń", "Najpierw wybierz produkt z listy", "OK");
		}
    }

    private void EditProduct(object sender, EventArgs e)
    {
		if (ProductCollectionView.SelectedItem is Produkt selectedProduct)
		{
			selectedProduct.Cena += 10;
		}
    }

    private async void NewProduct(object sender, EventArgs e)
    {
		await Shell.Current.GoToAsync(nameof(NewProduktPage));
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // po powrocie nie zostawiamy starego zaznaczenia
        ProductCollectionView.SelectedItem = null;
        RefreshCounter();
    }
}