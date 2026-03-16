using NUnit.Framework;
using TechTest.Api.Entities;

namespace TechTest.Api.Tests;

[TestFixture]
public class ProductTests
{
    [Test]
    public void Constructor_ValidInputs_CreatesProduct()
    {
        var product = new Product("Desktop PC", 1500m);

        Assert.That(product.Name, Is.EqualTo("Desktop PC"));
        Assert.That(product.CurrentPrice, Is.EqualTo(1500m));
        Assert.That(product.PricingHistory, Is.Empty);
    }

    [TestCase("")]
    [TestCase(" ")]
    [TestCase(null)]
    public void Constructor_InvalidName_ThrowsArgumentException(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => new Product(invalidName, 100m));
    }

    [Test]
    public void Constructor_NegativePrice_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Product("Mouse", -10m));
    }

    [Test]
    public void UpdatePrice_ValidPrice_UpdatesCurrentPriceAndAddsToHistory()
    {
        var product = new Product("Keyboard", 100m);

        product.UpdatePrice(120m);

        Assert.That(product.CurrentPrice, Is.EqualTo(120m));
        Assert.That(product.PricingHistory.Count, Is.EqualTo(1));
        Assert.That(product.PricingHistory.First().Price, Is.EqualTo(100m));
    }

    [Test]
    public void UpdatePrice_SamePrice_ThrowsArgumentException()
    {
        var product = new Product("Keyboard", 100m);

        Assert.Throws<ArgumentException>(() => product.UpdatePrice(100m));
    }

    [Test]
    public void UpdatePrice_NegativePrice_ThrowsArgumentException()
    {
        var product = new Product("Keyboard", 100m);

        Assert.Throws<ArgumentException>(() => product.UpdatePrice(-50m));
    }

    [Test]
    public void ApplyDiscount_ValidPercentage_UpdatesPriceAndAddsToHistory()
    {
        var product = new Product("Monitor", 200m);

        product.ApplyDiscount(15); 

        Assert.That(product.CurrentPrice, Is.EqualTo(170m));
        Assert.That(product.PricingHistory.Count, Is.EqualTo(1));
        Assert.That(product.PricingHistory.First().Price, Is.EqualTo(200m));
    }

    [TestCase(-1)]
    [TestCase(101)]
    public void ApplyDiscount_InvalidPercentage_ThrowsArgumentException(decimal invalidDiscount)
    {
        var product = new Product("Monitor", 200m);

        Assert.Throws<ArgumentException>(() => product.ApplyDiscount(invalidDiscount));
    }
}