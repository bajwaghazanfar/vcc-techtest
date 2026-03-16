using Microsoft.AspNetCore.Mvc;
using TechTest.Api.DTOs.Request;
using TechTest.Api.Entities;
using TechTest.Api.DTOs;
using TechTest.Api.DTOs.Response;
using ProductResponse = TechTest.Api.DTOs.ProductResponse;

namespace TechTest.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private static ICollection<Product> products = new List<Product>
    {
        new Product("Laptop", 1200.00m),
        new Product("Wireless Mouse", 45.50m),
        new Product("Mechanical Keyboard", 150.00m),
        new Product("27-inch Monitor", 300.00m),
        new Product("USB-C Hub", 25.99m),
        new Product("Noise Cancelling Headphones", 250.00m),
        new Product("Standing Desk", 450.00m),
        new Product("Ergonomic Chair", 350.00m),
        new Product("1080p Webcam", 80.00m),
        new Product("Condenser Microphone", 110.00m)
    };

    [HttpGet]
    public ActionResult<ApiResponse<IEnumerable<ProductResponse>>> GetProducts()
    {
        var responseData = products.Select(x => new ProductResponse(x.Id, x.Name, x.CurrentPrice, x.LastUpdated)).ToList();
        return Ok(ApiResponse<IEnumerable<ProductResponse>>.Ok(responseData));
    }
    
    [HttpGet("{id}")]
    public ActionResult<ApiResponse<ProductHistoryResponse>> GetProductHistory([FromRoute] Guid id)
    {
        var product = products.FirstOrDefault(x => x.Id == id);

        if (product == null)
        {
            return NotFound(ApiResponse<ProductHistoryResponse>.Error("Product not found."));
        }

        var responseData = new ProductHistoryResponse(
            product.Id, 
            product.Name, 
            product.CurrentPrice,
            product.PricingHistory.Select(x => new PriceHistoryItemResponse(x.Price, x.Date))
        );

        return Ok(ApiResponse<ProductHistoryResponse>.Ok(responseData));
    }
    
    [HttpPost("{id}/apply-discount")]
    public ActionResult<ApiResponse<DiscountResponse>> PostApplyDiscountToProduct([FromRoute] Guid id, [FromBody] ApplyDiscountRequest req)
    {
        var product = products.FirstOrDefault(x => x.Id == id);
        
        if (product == null)
        {
            return NotFound(ApiResponse<DiscountResponse>.Error("Product not found."));
        }

        var originalPrice = product.CurrentPrice;
        
        try
        {
            product.ApplyDiscount(req.DiscountPercentage);
            
            var responseData = new DiscountResponse(product.Id, product.Name, originalPrice, product.CurrentPrice);
            return Ok(ApiResponse<DiscountResponse>.Ok(responseData));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<DiscountResponse>.Error(ex.Message));
        }
    }
    
    [HttpPut("{id}/update-price")]
    public ActionResult<ApiResponse<UpdateProductPriceResponse>> PutUpdateProductPrice([FromRoute] Guid id, [FromBody] UpdatePriceRequest req)
    {
        var product = products.FirstOrDefault(x => x.Id == id);
        
        if (product == null)
        {
            return NotFound(ApiResponse<UpdateProductPriceResponse>.Error("Product not found."));
        }
        
        try
        {
            product.UpdatePrice(req.NewPrice);
            
            var responseData = new UpdateProductPriceResponse(product.Id, product.Name, product.CurrentPrice, product.LastUpdated);
            return Ok(ApiResponse<UpdateProductPriceResponse>.Ok(responseData));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<UpdateProductPriceResponse>.Error(ex.Message));
        }
    }
}