using Microsoft.AspNetCore.Components;
using Radzen;
using TechTest.Client.Models;

namespace TechTest.Client.Components.Pages;

public partial class ProductDetail : ComponentBase
{
    [Parameter]
    public Guid Id { get; set; }

    private ProductHistoryResponse? _productHistory;
    
    private decimal _newPrice;
    private decimal _discount;

    private string? _message;
    private AlertStyle _alertStyle = AlertStyle.Info;

    protected override async Task OnInitializedAsync()
    {
        await LoadProductDataAsync();
    }

    private async Task LoadProductDataAsync()
    {
        var response = await ApiService.GetProductHistoryAsync(Id);
        if (response?.Success == true)
        {
            _productHistory = response.Data;
            _newPrice = _productHistory?.CurrentPrice ?? 0;
        }
    }

    private async Task UpdatePriceAsync()
    {
        _message = null;
        var response = await ApiService.UpdatePriceAsync(Id, _newPrice);

        if (response != null && response.Success)
        {
            ShowMessage("Price updated successfully!", AlertStyle.Success);
            await LoadProductDataAsync(); 
            StateHasChanged();
        }
        else
        {
            ShowMessage(response?.ErrorMessage ?? "Failed to update price.", AlertStyle.Danger);
        }
    }

    private async Task ApplyDiscountAsync()
    {
        _message = null;
        var response = await ApiService.ApplyDiscountAsync(Id, _discount);

        if (response != null && response.Success)
        {
            ShowMessage($"Discount applied! New price is {response.Data?.DiscountedPrice:C}", AlertStyle.Success);
            await LoadProductDataAsync(); 
            StateHasChanged();
        }
        else
        {
            ShowMessage(response?.ErrorMessage ?? "Failed to apply discount.", AlertStyle.Danger);
        }
    }

    private void ShowMessage(string text, AlertStyle style)
    {
        _message = text;
        _alertStyle = style;
    }
}