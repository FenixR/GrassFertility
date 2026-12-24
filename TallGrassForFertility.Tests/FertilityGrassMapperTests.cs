using TallGrassForFertility;
using Xunit;

namespace TallGrassForFertility.Tests;

public class FertilityGrassMapperTests
{
    [Theory]
    [InlineData("soil-verylow-normal", "veryshort")]
    [InlineData("soil-verylow-none", "veryshort")]
    [InlineData("game:soil-low-sparse", "short")]
    [InlineData("soil-medium-normal", "medium")]
    [InlineData("soil-high-normal", "verytall")]
    public void TryGetTargetStage_MapsFixedSoilLevels(string soilCode, string expectedStage)
    {
        bool ok = FertilityGrassMapper.TryGetTargetStage(soilCode, () => 0.0, out string stage);

        Assert.True(ok);
        Assert.Equal(expectedStage, stage);
    }

    [Theory]
    [InlineData(0.0, "tall")]
    [InlineData(0.499, "tall")]
    [InlineData(0.5, "verytall")]
    [InlineData(0.99, "verytall")]
    public void TryGetTargetStage_CompostSplitsFiftyFifty(double roll, string expectedStage)
    {
        bool ok = FertilityGrassMapper.TryGetTargetStage("soil-compost-normal", () => roll, out string stage);

        Assert.True(ok);
        Assert.Equal(expectedStage, stage);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("farmland-dry-low")]
    [InlineData("farmland-moist-high")]
    [InlineData("game:farmland-moist-compost")]
    [InlineData("gravel-granite")]
    [InlineData("soil-unknown-normal")]
    public void TryGetTargetStage_IgnoresFarmlandAndNonSoil(string? blockCode)
    {
        bool ok = FertilityGrassMapper.TryGetTargetStage(blockCode, () => 0.25, out string stage);

        Assert.False(ok);
        Assert.Equal(string.Empty, stage);
    }

    [Theory]
    [InlineData("soil-verylow-normal", "short", "veryshort")]
    [InlineData("soil-verylow-normal", "verytall", "veryshort")]
    [InlineData("soil-low-normal", "mediumshort", "short")]
    [InlineData("soil-low-normal", "tall", "short")]
    [InlineData("soil-medium-normal", "tall", "medium")]
    [InlineData("soil-medium-normal", "verytall", "medium")]
    public void TryCapStage_CapsStagesAboveSoilMax(string soilCode, string current, string expectedCap)
    {
        bool capped = FertilityGrassMapper.TryCapStage(soilCode, current, out string result);

        Assert.True(capped);
        Assert.Equal(expectedCap, result);
    }

    [Theory]
    [InlineData("soil-verylow-normal", "veryshort")]
    [InlineData("soil-low-normal", "veryshort")]
    [InlineData("soil-low-normal", "short")]
    [InlineData("soil-medium-normal", "mediumshort")]
    [InlineData("soil-medium-normal", "medium")]
    [InlineData("soil-compost-normal", "tall")]
    [InlineData("soil-compost-normal", "verytall")]
    [InlineData("soil-high-normal", "verytall")]
    [InlineData("farmland-moist-low", "verytall")]
    public void TryCapStage_KeepsShorterOrEqualAndIgnoresFarmland(string soilCode, string current)
    {
        bool capped = FertilityGrassMapper.TryCapStage(soilCode, current, out string result);

        Assert.False(capped);
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void BuildTallGrassCode_PreservesDomainAndCover()
    {
        Assert.Equal("game:tallgrass-short-snow2", FertilityGrassMapper.BuildTallGrassCode("game", "short", "snow2"));
        Assert.Equal("game:tallgrass-tall-free", FertilityGrassMapper.BuildTallGrassCode("", "tall", ""));
    }

    [Theory]
    [InlineData("soil-verylow-normal", "veryshort")]
    [InlineData("soil-low-normal", "short")]
    [InlineData("soil-medium-normal", "medium")]
    [InlineData("soil-compost-normal", "verytall")]
    [InlineData("soil-high-normal", "verytall")]
    public void TryGetMaxStage_ReturnsExpectedCap(string soilCode, string expectedMax)
    {
        bool ok = FertilityGrassMapper.TryGetMaxStage(soilCode, out string maxStage);

        Assert.True(ok);
        Assert.Equal(expectedMax, maxStage);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("farmland-dry-high")]
    [InlineData("soil-unknown-normal")]
    [InlineData("soil-")]
    [InlineData("soil--normal")]
    public void TryGetMaxStage_RejectsInvalidAndUnknown(string? soilCode)
    {
        bool ok = FertilityGrassMapper.TryGetMaxStage(soilCode, out string maxStage);

        Assert.False(ok);
        Assert.Equal(string.Empty, maxStage);
    }

    [Theory]
    [InlineData(":soil-low-normal", "short")]
    [InlineData("soil-low", "short")]
    [InlineData("game:soil-high", "verytall")]
    public void TryGetTargetStage_HandlesEdgeCodeFormats(string soilCode, string expectedStage)
    {
        bool ok = FertilityGrassMapper.TryGetTargetStage(soilCode, () => 0.0, out string stage);

        Assert.True(ok);
        Assert.Equal(expectedStage, stage);
    }

    [Theory]
    [InlineData("soil-low-normal", null)]
    [InlineData("soil-low-normal", "")]
    [InlineData("soil-low-normal", "eaten")]
    [InlineData("soil-low-normal", "customstage")]
    public void TryCapStage_RejectsMissingOrUnknownCurrentStage(string soilCode, string? currentStage)
    {
        bool capped = FertilityGrassMapper.TryCapStage(soilCode, currentStage, out string result);

        Assert.False(capped);
        Assert.Equal(string.Empty, result);
    }
}
