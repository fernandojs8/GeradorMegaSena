using Gerador.Mega.Sena.Domain.Services;

namespace Gerador.Mega.Sena.Tests.Domain;

public sealed class UniquePlayGeneratorTests
{
    [Fact]
    public void Generate_WithFeasibleRequest_GeneratesRequestedUniqueCount()
    {
        var generator = new UniquePlayGenerator();

        PlayBatchResult result = generator.Generate(minNumber: 1, maxNumber: 10, picksPerPlay: 3, playCount: 20);

        Assert.Equal(20, result.Plays.Count);
        Assert.Equal(20, result.Plays.Distinct().Count());
        Assert.Null(result.Warning);
    }

    [Fact]
    public void Generate_EachPlayContainsExpectedAmountAndRange()
    {
        var generator = new UniquePlayGenerator();

        PlayBatchResult result = generator.Generate(minNumber: 1, maxNumber: 15, picksPerPlay: 5, playCount: 8);

        foreach (string play in result.Plays)
        {
            int[] numbers = play.Split(" - ").Select(int.Parse).ToArray();

            Assert.Equal(5, numbers.Length);
            Assert.All(numbers, n => Assert.InRange(n, 1, 15));
            Assert.Equal(numbers.Length, numbers.Distinct().Count());
            Assert.True(numbers.SequenceEqual(numbers.OrderBy(x => x)));
        }
    }

    [Fact]
    public void GenerateColumnar_CreatesSevenColumnsWithRequestedPicks()
    {
        var generator = new UniquePlayGenerator();

        PlayBatchResult result = generator.GenerateColumnar(
            minNumber: 0,
            maxNumber: 9,
            picksPerColumn: 2,
            columnCount: 7,
            playCount: 5);

        Assert.Equal(5, result.Plays.Count);
        Assert.Equal(5, result.Plays.Distinct().Count());

        foreach (string play in result.Plays)
        {
            string[] columns = play.Split(" | ");
            Assert.Equal(7, columns.Length);
            foreach (string column in columns)
            {
                int[] numbers = column.Split(',').Select(int.Parse).ToArray();
                Assert.Equal(2, numbers.Length);
                Assert.All(numbers, n => Assert.InRange(n, 0, 9));
            }
        }
    }

    [Fact]
    public void GenerateWithBonus_AppendsTrevoPool()
    {
        var generator = new UniquePlayGenerator();

        PlayBatchResult result = generator.GenerateWithBonus(
            minNumber: 1,
            maxNumber: 50,
            picksPerPlay: 6,
            bonusMinNumber: 1,
            bonusMaxNumber: 6,
            bonusPicks: 2,
            playCount: 4);

        Assert.Equal(4, result.Plays.Count);
        foreach (string play in result.Plays)
        {
            Assert.Contains("| Trevos:", play);
            string[] parts = play.Split("| Trevos:");
            Assert.Equal(2, parts.Length);
            Assert.Equal(6, parts[0].Split(" - ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Length);
            Assert.Equal(2, parts[1].Split(" - ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Length);
        }
    }
}
