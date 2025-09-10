using Product;
namespace Product.Test;

public class UnitTest1
{
    [Fact]
    public void Add_TwoNumbers_ReturnsSum()
    {
        var result = Product.Prod.Add(3, 2);
        Assert.Equal(5, result);
    }
}