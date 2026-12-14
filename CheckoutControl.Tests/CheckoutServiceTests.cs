using CheckoutControl.Core;
using Moq;
using NUnit.Framework;
using System.Runtime.CompilerServices;

namespace CheckoutControl.Tests;

[TestFixture]
public class CheckoutServiceTests
{
    // Един примерен тест. НЕ го изтривайте.
    [Test]
    public void IsFreeDelivery_Amount150_ReturnsTrue()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        bool actual = checkout.IsFreeDelivery(150m);

        // Assert
        Assert.That(actual, Is.True);
    }

    // ТУК ДОБАВЕТЕ СВОИТЕ ТЕСТОВЕ.
    // 1) [TestCase] за 99, 100 и 101
    [TestCase(99, false)]
    [TestCase(100, true)]
    [TestCase(101, true)]
    public void IsFreeDelivery_ReturnsCorrectValue(decimal amount, bool expected)
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        bool current = checkout.IsFreeDelivery(amount);

        Assert.That(current, Is.EqualTo(expected));
    }


    // 2) Assert.Throws при отрицателна сума

    [Test]
    public void IsFreeDelivery_ThrowsException()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        Assert.Throws<ArgumentOutOfRangeException>(() => checkout.IsFreeDelivery(-1m));
    }
    // 3) Setup / Returns + Assert.That за промокод SAVE10
    [Test]
    public void CalculateFinalPrice_ReturnsCorrectCalculation()
    {
        var discountMock = new Mock<IDiscountService>();
        discountMock.Setup(x => x.GetDiscount("SAVE10")).Returns(10m);
        var checkout = new CheckoutService(discountMock.Object);

        decimal finalPrice = checkout.CalculateFinalPrice(80, "SAVE10");
        Assert.That(finalPrice, Is.EqualTo(70m));
        discountMock.Verify(x => x.GetDiscount("SAVE10"),Times.Once());
    }



    // 4) Verify / Times.Once за SAVE10
    // 5) Verify / Times.Never за празен промокод
    [Test]
    public void GetDiscount_ReturnsCorrectPromo()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        decimal finalprice = checkout.CalculateFinalPrice(80m, "");

        Assert.That(finalprice, Is.EqualTo(80m));
        discountMock.Verify(x => x.GetDiscount(It.IsAny<string>()), Times.Never);
    }
}
