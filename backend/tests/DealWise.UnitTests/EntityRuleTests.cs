using DealWise.Domain.Lists;
using DealWise.Domain.Savings;
using Xunit;

namespace DealWise.UnitTests;

public class EntityRuleTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void List_item_rejects_a_quantity_outside_one_to_ten(int quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ShoppingListItem(1, 1, quantity));

    [Fact]
    public void List_rejects_a_blank_name_and_a_negative_budget()
    {
        var list = new ShoppingList(1, "Home", null);
        Assert.Throws<ArgumentException>(() => list.Update(" ", null));
        Assert.Throws<ArgumentOutOfRangeException>(() => list.Update("Home", -1));
    }

    [Fact]
    public void Voucher_keeps_to_its_bank_and_monthly_limit()
    {
        var voucher = new VoucherOffer
        {
            MerchantId = 1, Code = "V", Seller = "S", DiscountPercent = 5, Denomination = 100,
            MaximumFaceValue = 10_000, MonthlyLimit = 1_000, BankId = 7,
            ValidFrom = DateTime.UnixEpoch, SourceUrl = "https://example.invalid"
        };
        Assert.Equal(1_000, voucher.FaceValueFor(5_000));
        Assert.False(voucher.IsOpenTo([1]));
        Assert.True(voucher.IsOpenTo([7]));
    }
}
