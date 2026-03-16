using Microsoft.AspNetCore.Components;
using TechTest.Client.Models;

namespace TechTest.Client.Components.Pages;

public partial class ProductList : ComponentBase
{
    private List<ProductResponse>? _products;

    protected override async Task OnInitializedAsync()
    {
        _products = await ApiService.GetProductsAsync();
    }

    private void NavigateToDetails(Guid id)
    {
        NavigationManager.NavigateTo($"/product/{id}");
    }
}