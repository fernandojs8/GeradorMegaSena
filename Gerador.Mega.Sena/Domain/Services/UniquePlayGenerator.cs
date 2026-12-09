namespace Gerador.Mega.Sena.Domain.Services;

/// <summary>
/// Generates unique plays for lottery modalities supported by the domain.
/// </summary>
internal sealed class UniquePlayGenerator
{
    private const int MaxAttemptsMultiplier = 200;

    public PlayBatchResult Generate(int minNumber, int maxNumber, int picksPerPlay, int playCount)
    {
        int rangeSize = (maxNumber - minNumber) + 1;
        int attempts = 0;
        int maxAttempts = Math.Max(playCount * MaxAttemptsMultiplier, 1000);

        var random = new Random();
        var plays = new List<string>(playCount);
        var playIndex = new HashSet<string>();

        while (plays.Count < playCount && attempts < maxAttempts)
        {
            var candidate = GenerateSinglePlay(random, minNumber, rangeSize, picksPerPlay)
                .OrderBy(x => x)
                .Select(FormatNumber);

            string play = string.Join(" - ", candidate);
            attempts++;

            if (playIndex.Add(play))
            {
                plays.Add(play);
            }
        }

        return CreateResult(plays, playCount);
    }

    /// <summary>
    /// Generates Super Sete-like plays: fixed columns, each with the same pick count.
    /// </summary>
    public PlayBatchResult GenerateColumnar(
        int minNumber,
        int maxNumber,
        int picksPerColumn,
        int columnCount,
        int playCount)
    {
        int rangeSize = (maxNumber - minNumber) + 1;
        int attempts = 0;
        int maxAttempts = Math.Max(playCount * MaxAttemptsMultiplier, 1000);

        var random = new Random();
        var plays = new List<string>(playCount);
        var playIndex = new HashSet<string>();

        while (plays.Count < playCount && attempts < maxAttempts)
        {
            var columns = new List<string>(columnCount);
            for (int column = 0; column < columnCount; column++)
            {
                var numbers = GenerateSinglePlay(random, minNumber, rangeSize, picksPerColumn)
                    .OrderBy(x => x)
                    .Select(n => n.ToString());
                columns.Add(string.Join(",", numbers));
            }

            string play = string.Join(" | ", columns);
            attempts++;

            if (playIndex.Add(play))
            {
                plays.Add(play);
            }
        }

        return CreateResult(plays, playCount);
    }

    /// <summary>
    /// Generates plays with a main pool plus a bonus pool (e.g. +Milionária trevos).
    /// </summary>
    public PlayBatchResult GenerateWithBonus(
        int minNumber,
        int maxNumber,
        int picksPerPlay,
        int bonusMinNumber,
        int bonusMaxNumber,
        int bonusPicks,
        int playCount)
    {
        int rangeSize = (maxNumber - minNumber) + 1;
        int bonusRangeSize = (bonusMaxNumber - bonusMinNumber) + 1;
        int attempts = 0;
        int maxAttempts = Math.Max(playCount * MaxAttemptsMultiplier, 1000);

        var random = new Random();
        var plays = new List<string>(playCount);
        var playIndex = new HashSet<string>();

        while (plays.Count < playCount && attempts < maxAttempts)
        {
            var main = GenerateSinglePlay(random, minNumber, rangeSize, picksPerPlay)
                .OrderBy(x => x)
                .Select(FormatNumber);

            var bonus = GenerateSinglePlay(random, bonusMinNumber, bonusRangeSize, bonusPicks)
                .OrderBy(x => x)
                .Select(n => n.ToString());

            string play = $"{string.Join(" - ", main)} | Trevos: {string.Join(" - ", bonus)}";
            attempts++;

            if (playIndex.Add(play))
            {
                plays.Add(play);
            }
        }

        return CreateResult(plays, playCount);
    }

    private static PlayBatchResult CreateResult(IReadOnlyList<string> plays, int requestedCount)
    {
        return new PlayBatchResult(
            plays,
            plays.Count < requestedCount
                ? "Nao foi possivel concluir todas as jogadas no tempo esperado. Tente reduzir a quantidade solicitada."
                : null);
    }

    private static IEnumerable<int> GenerateSinglePlay(Random random, int minNumber, int rangeSize, int picksPerPlay)
    {
        var pool = Enumerable.Range(minNumber, rangeSize).ToList();

        for (int i = 0; i < picksPerPlay; i++)
        {
            int drawnIndex = random.Next(i, pool.Count);
            int temp = pool[i];
            pool[i] = pool[drawnIndex];
            pool[drawnIndex] = temp;
        }

        return pool.Take(picksPerPlay);
    }

    private static string FormatNumber(int value)
    {
        return value < 10 ? $"0{value}" : value.ToString();
    }
}

/// <summary>
/// Represents generated plays and optional warning.
/// </summary>
internal sealed class PlayBatchResult
{
    public PlayBatchResult(IReadOnlyList<string> plays, string? warning)
    {
        Plays = plays;
        Warning = warning;
    }

    public IReadOnlyList<string> Plays { get; }

    public string? Warning { get; }
}
