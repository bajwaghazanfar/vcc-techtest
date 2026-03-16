using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using TechTest.Api.Controllers;
using TechTest.Api.DTOs;
using TechTest.Api.DTOs.Request;
using TechTest.Api.DTOs.Response;
using ProductResponse = TechTest.Api.DTOs.ProductResponse;

namespace TechTest.Api.Tests;

[TestFixture]
public class ProductControllerTests
{
    private ProductController _controller;

    [SetUp]
    public void Setup()
    {
        _controller = new ProductController();
    }

    private Guid GetValidProductId()
    {
        var result = _controller.GetProducts().Result as OkObjectResult;
        var response = result?.Value as ApiResponse<IEnumerable<ProductResponse>>;
        return response!.Data!.First().Id;
    }

    [Test]
    public void GetProducts_ReturnsOkWithProducts()
    {
        var result = _controller.GetProducts().Result as OkObjectResult;
        
        Assert.That(result, Is.Not.Null);
        Assert.That(result.StatusCode, Is.EqualTo(200));

        var response = result.Value as ApiResponse<IEnumerable<ProductResponse>>;
        Assert.That(response, Is.Not.Null);
        Assert.That(response.Success, Is.True);
        Assert.That(response.Data, Is.Not.Empty);
    }

    [Test]
    public void GetProductHistory_ValidId_ReturnsOk()
    {
        var validId = GetValidProductId();

        var result = _controller.GetProductHistory(validId).Result as OkObjectResult;

        Assert.That(result, Is.Not.Null);
        Assert.That(result.StatusCode, Is.EqualTo(200));

        var response = result.Value as ApiResponse<ProductHistoryResponse>;
        Assert.That(response!.Success, Is.True);
        Assert.That(response.Data!.Id, Is.EqualTo(validId));
    }

    [Test]
    public void GetProductHistory_InvalidId_ReturnsNotFound()
    {
        var invalidId = Guid.NewGuid();

        var result = _controller.GetProductHistory(invalidId).Result as NotFoundObjectResult;

        Assert.That(result, Is.Not.Null);
        Assert.That(result.StatusCode, Is.EqualTo(404));

        var response = result.Value as ApiResponse<ProductHistoryResponse>;
        Assert.That(response!.Success, Is.False);
    }

    [Test]
    public void PutUpdateProductPrice_ValidRequest_ReturnsOk()
    {
        var validId = GetValidProductId();
        var request = new UpdatePriceRequest(999.99m);

        var result = _controller.PutUpdateProductPrice(validId, request).Result as OkObjectResult;

        Assert.That(result, Is.Not.Null);
        Assert.That(result.StatusCode, Is.EqualTo(200));

        var response = result.Value as ApiResponse<UpdateProductPriceResponse>;
        Assert.That(response!.Success, Is.True);
    }

    [Test]
    public void PutUpdateProductPrice_InvalidPrice_ReturnsBadRequest()
    {
        var validId = GetValidProductId();
        var request = new UpdatePriceRequest(-50m); 

        var result = _controller.PutUpdateProductPrice(validId, request).Result as BadRequestObjectResult;

        Assert.That(result, Is.Not.Null);
        Assert.That(result.StatusCode, Is.EqualTo(400));

        var response = result.Value as ApiResponse<UpdateProductPriceResponse>;
        Assert.That(response!.Success, Is.False);
    }

    [Test]
    public void PostApplyDiscount_ValidRequest_ReturnsOk()
    {
        var validId = GetValidProductId();
        var request = new ApplyDiscountRequest(10); 

        var result = _controller.PostApplyDiscountToProduct(validId, request).Result as OkObjectResult;

        Assert.That(result, Is.Not.Null);
        Assert.That(result.StatusCode, Is.EqualTo(200));

        var response = result.Value as ApiResponse<DiscountResponse>;
        Assert.That(response!.Success, Is.True);
        Assert.That(response.Data!.DiscountedPrice, Is.LessThan(response.Data.OriginalPrice));
    }
}