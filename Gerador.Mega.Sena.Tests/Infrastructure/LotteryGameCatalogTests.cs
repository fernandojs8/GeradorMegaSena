using Gerador.Mega.Sena.Domain.Entities;
using Gerador.Mega.Sena.Infrastructure.Catalog;

namespace Gerador.Mega.Sena.Tests.Infrastructure;

public sealed class LotteryGameCatalogTests
{
    [Fact]
    public void GetAll_ReturnsAllNineGames()
    {
        var catalog = new LotteryGameCatalog();

        IReadOnlyList<LotteryGame> games = catalog.GetAll();

        Assert.Equal(9, games.Count);
    }

    [Theory]
    [InlineData("mega-sena")]
    [InlineData("lotofacil")]
    [InlineData("quina")]
    [InlineData("lotomania")]
    [InlineData("dupla-sena")]
    [InlineData("timemania")]
    [InlineData("dia-de-sorte")]
    [InlineData("super-sete")]
    [InlineData("mais-milionaria")]
    public void GetById_WithKnownId_ReturnsGame(string id)
    {
        var catalog = new LotteryGameCatalog();

        LotteryGame? game = catalog.GetById(id);

        Assert.NotNull(game);
        Assert.Equal(id, game.Id);
    }

    [Fact]
    public void GetById_WithUnknownId_ReturnsNull()
    {
        var catalog = new LotteryGameCatalog();

        LotteryGame? game = catalog.GetById("inexistente");

        Assert.Null(game);
    }

    [Fact]
    public void Timemania_HasSpecialPickWithTeams()
    {
        var catalog = new LotteryGameCatalog();

        LotteryGame? game = catalog.GetById("timemania");

        Assert.NotNull(game);
        Assert.True(game.HasSpecialPick);
        Assert.NotNull(game.SpecialPickLabel);
        Assert.NotNull(game.SpecialPickOptions);
        Assert.True(game.SpecialPickOptions.Count >= 10);
    }

    [Fact]
    public void DiaDeSorte_HasSpecialPickWithTwelveMonths()
    {
        var catalog = new LotteryGameCatalog();

        LotteryGame? game = catalog.GetById("dia-de-sorte");

        Assert.NotNull(game);
        Assert.True(game.HasSpecialPick);
        Assert.Equal(12, game.SpecialPickOptions!.Count);
    }

    [Fact]
    public void SuperSete_IsColumnarWithSevenColumns()
    {
        var catalog = new LotteryGameCatalog();

        LotteryGame? game = catalog.GetById("super-sete");

        Assert.NotNull(game);
        Assert.Equal(LotteryPlayMode.Columnar, game.PlayMode);
        Assert.Equal(7, game.ColumnCount);
        Assert.Equal(0, game.MinNumber);
        Assert.Equal(9, game.MaxNumber);
        Assert.Equal(1, game.MinPicks);
        Assert.Equal(3, game.MaxPicks);
        Assert.False(game.HasSpecialPick);
    }

    [Fact]
    public void MaisMilionaria_HasBonusPoolAndTrevoOptions()
    {
        var catalog = new LotteryGameCatalog();

        LotteryGame? game = catalog.GetById("mais-milionaria");

        Assert.NotNull(game);
        Assert.Equal(LotteryPlayMode.WithBonusPool, game.PlayMode);
        Assert.True(game.HasBonusPool);
        Assert.Equal(1, game.MinNumber);
        Assert.Equal(50, game.MaxNumber);
        Assert.Equal(6, game.MinPicks);
        Assert.Equal(12, game.MaxPicks);
        Assert.Equal(1, game.BonusMinNumber);
        Assert.Equal(6, game.BonusMaxNumber);
        Assert.Equal(2, game.BonusMinPicks);
        Assert.Equal(6, game.BonusMaxPicks);
        Assert.True(game.HasSpecialPick);
        Assert.Equal(5, game.SpecialPickOptions!.Count);
    }

    [Theory]
    [InlineData("mega-sena")]
    [InlineData("lotofacil")]
    [InlineData("quina")]
    [InlineData("lotomania")]
    [InlineData("dupla-sena")]
    [InlineData("super-sete")]
    public void GamesWithoutSpecialPick_HasSpecialPickIsFalse(string id)
    {
        var catalog = new LotteryGameCatalog();

        LotteryGame? game = catalog.GetById(id);

        Assert.NotNull(game);
        Assert.False(game.HasSpecialPick);
    }

    [Fact]
    public void AllGames_HaveValidMinMaxPickRange()
    {
        var catalog = new LotteryGameCatalog();

        foreach (LotteryGame game in catalog.GetAll())
        {
            Assert.True(game.MinPicks >= 1, $"{game.Id}: MinPicks must be >= 1");
            Assert.True(game.MaxPicks >= game.MinPicks, $"{game.Id}: MaxPicks must be >= MinPicks");
            Assert.True(game.MinNumber >= 0, $"{game.Id}: MinNumber must be >= 0");
            Assert.True(game.MaxNumber >= game.MinNumber, $"{game.Id}: MaxNumber must be >= MinNumber");
        }
    }
}
