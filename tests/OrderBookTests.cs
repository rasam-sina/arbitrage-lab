using ArbitrageLab;

public class OrderBookTests
{
    private static Request Market => new([new(100, 4)], [new(102, 4)], 10, 500, 4);

    [Fact]
    public void ChargesBothLegs()
    {
        var quote = OrderBook.Match(Market);
        Assert.Equal(400.4m, quote.Cost);
        Assert.Equal(8, quote.Gross);
        Assert.Equal(0.808m, quote.Fees);
        Assert.Equal(7.192m, quote.Net);
    }

    [Theory]
    [InlineData(0, 4, 0)]
    [InlineData(100, 4, 0)]
    [InlineData(201, 4, 2)]
    [InlineData(500, 0, 0)]
    [InlineData(500, 1, 1)]
    public void RespectsBalances(int cash, int inventory, int expected) =>
        Assert.Equal(expected, OrderBook.Match(Market with { Cash = cash, Inventory = inventory }).Units);

    [Fact]
    public void FeesCanEraseSpread() =>
        Assert.Empty(OrderBook.Match(Market with { FeeBps = 100 }).Fills);

    [Fact]
    public void CrossesLevelsWithoutMutatingInput()
    {
        var market = Market with
        {
            Asks = [new(103, 1), new(101, 2), new(100, 1)],
            Bids = [new(102, 3), new(105, 1)]
        };
        var quote = OrderBook.Match(market);
        Assert.Equal(3, quote.Units);
        Assert.Equal(7, quote.Gross);
        Assert.Equal(quote.Net, quote.Fills.Sum(x => x.Net));
        Assert.Equal(103, market.Asks[0].Price);
    }

    [Fact]
    public void InvalidLevelFails() => Assert.Throws<ArgumentException>(() =>
        OrderBook.Match(Market with { Asks = [new(0, 1)] }));
}
