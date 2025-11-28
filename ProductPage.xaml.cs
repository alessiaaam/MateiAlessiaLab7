using MateiAlessiaLab7.Models;

namespace MateiAlessiaLab7;

public partial class ProductPage : ContentPage
{
    ShopList sl;

    public ProductPage(ShopList slist)
    {
        InitializeComponent();
        sl = slist;
        BindingContext = new Product();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listView.ItemsSource = await App.Database.GetProductsAsync();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var product = (Product)BindingContext;

        if (string.IsNullOrWhiteSpace(product.Description))
            return;

        await App.Database.SaveProductAsync(product);
        listView.ItemsSource = await App.Database.GetProductsAsync();

        BindingContext = new Product();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var product = listView.SelectedItem as Product;
        if (product == null)
            return;

        await App.Database.DeleteProductAsync(product);
        listView.ItemsSource = await App.Database.GetProductsAsync();

        listView.SelectedItem = null;
        BindingContext = new Product();
    }

    async void OnAddButtonClicked(object sender, EventArgs e)
    {
        if (listView.SelectedItem == null)
            return;

        var p = listView.SelectedItem as Product;

        var lp = new ListProduct()
        {
            ShopListID = sl.ID,
            ProductID = p.ID
        };

        await App.Database.SaveListProductAsync(lp);
        p.ListProducts = new List<ListProduct> { lp };

        await Navigation.PopAsync();
    }
}
