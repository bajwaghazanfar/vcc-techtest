namespace TechTest.Api.Entities;

public record PriceHistoryEntry(decimal Price, DateTime Date);
public sealed record Product
{
    public Guid Id { get; init; } =  Guid.NewGuid();
    public string Name { get; init; }
    public decimal CurrentPrice { get; private set; }
    public DateTime LastUpdated { get; private set; }
    public ICollection<PriceHistoryEntry> PricingHistory { get; } = new List<PriceHistoryEntry>();


    public Product(string name, decimal initialPrice)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty.");
            
        if (initialPrice < 0)
            throw new ArgumentException("Price cannot be negative.");
        
        Name = name;
        CurrentPrice = initialPrice;
        LastUpdated = DateTime.UtcNow;
        
    }

    public void UpdatePrice(decimal price)
    {
        if (CurrentPrice.Equals(price))
        {
          throw new ArgumentException("New price cannot be the same as current price.");  
        }

        if (price < 0)
        {
            throw new ArgumentException("Price cannot be negative.");
        }
        
        AddToHistory(CurrentPrice);
        CurrentPrice = price;
        LastUpdated = DateTime.UtcNow;
    }

    public void ApplyDiscount(decimal discount)
    {
        if (discount < 0)
        {
            throw new ArgumentException("Discount cannot be negative.");
        }

        if (discount > 100)
        {
            throw new ArgumentException("Discount cannot be greater than 100.");
        }
     
        AddToHistory(CurrentPrice);
        decimal discountAmount = CurrentPrice * (discount / 100);
        CurrentPrice = Math.Round(CurrentPrice - discountAmount, 2); 
        LastUpdated = DateTime.UtcNow;
    }
    
    private void AddToHistory(decimal oldPrice)
    {
        PricingHistory.Add(new PriceHistoryEntry(oldPrice, DateTime.UtcNow));
    }
    
}