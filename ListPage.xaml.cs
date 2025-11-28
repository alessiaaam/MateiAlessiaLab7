using MateiAlessiaLab7.Models;

namespace MateiAlessiaLab7;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var shopl = (ShopList)BindingContext;

        listView.ItemsSource =
            await App.Database.GetListProductsAsync(shopl.ID);
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)this.BindingContext)
        {
            BindingContext = new Product()
        });
    }

    async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        var shopl = (ShopList)BindingContext;

        if (listView.SelectedItem == null)
            return;

        var selectedProduct = listView.SelectedItem as Product;

        var listProductEntry = new ListProduct()
        {
            ShopListID = shopl.ID,
            ProductID = selectedProduct.ID
        };

        await App.Database.DeleteListProductAsync(listProductEntry);

        listView.ItemsSource =
            await App.Database.GetListProductsAsync(shopl.ID);
    }
}
