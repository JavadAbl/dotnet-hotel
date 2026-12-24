using Xunit;
using DotnetHotel.Domain.Modules.Catalog;

namespace DotnetHotel.UnitTests;

public sealed class CatalogItemTests
{
    [Fact]
    public void Constructor_TrimsNameAndDescription()
    {
        var item = new CatalogItem("  Room  ", "  A room  ");

        Assert.Equal("Room", item.Name);
        Assert.Equal("A room", item.Description);
        Assert.True(item.IsActive);
    }

    [Fact]
    public void Update_ChangesValuesAndTimestamp()
    {
        var item = new CatalogItem("Room", null);
        var originalUpdatedAt = item.UpdatedAtUtc;

        item.Update("Suite", "Large room", false);

        Assert.Equal("Suite", item.Name);
        Assert.Equal("Large room", item.Description);
        Assert.False(item.IsActive);
        Assert.True(item.UpdatedAtUtc >= originalUpdatedAt);
    }
}
