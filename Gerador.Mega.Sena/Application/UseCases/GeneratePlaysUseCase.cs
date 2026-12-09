using Gerador.Mega.Sena.Application.Abstractions;
using Gerador.Mega.Sena.Domain.Entities;
using Gerador.Mega.Sena.Domain.Services;

namespace Gerador.Mega.Sena.Application.UseCases;

/// <summary>
/// Coordinates validation and generation of lottery plays.
/// </summary>
internal sealed class GeneratePlaysUseCase
{
    private const int MaxAllowedPlayCount = 100000;

    private readonly ILotteryGameCatalog _catalog;
    private readonly UniquePlayGenerator _generator;

    public GeneratePlaysUseCase(ILotteryGameCatalog catalog, UniquePlayGenerator generator)
    {
        _catalog = catalog;
        _generator = generator;
    }

    public GeneratePlaysResult Execute(GeneratePlaysRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.GameId))
        {
            return GeneratePlaysResult.Fail("Modalidade invalida.");
        }

        if (request.PlayCount <= 0)
        {
            return GeneratePlaysResult.Fail("Quantidade de jogadas deve ser maior que zero.");
        }

        if (request.PlayCount > MaxAllowedPlayCount)
        {
            return GeneratePlaysResult.Fail($"Quantidade de jogadas excede o limite de seguranca de {MaxAllowedPlayCount}.");
        }

        var game = _catalog.GetById(request.GameId.Trim());
        if (game is null)
        {
            return GeneratePlaysResult.Fail("Modalidade nao encontrada.");
        }

        if (request.PicksPerPlay < game.MinPicks || request.PicksPerPlay > game.MaxPicks)
        {
            return GeneratePlaysResult.Fail(
                $"Quantidade invalida para {game.Name}. Use de {game.MinPicks} a {game.MaxPicks} numeros.");
        }

        return game.PlayMode switch
        {
            LotteryPlayMode.Columnar => ExecuteColumnar(game, request),
            LotteryPlayMode.WithBonusPool => ExecuteWithBonus(game, request),
            _ => ExecuteStandard(game, request)
        };
    }

    private GeneratePlaysResult ExecuteStandard(LotteryGame game, GeneratePlaysRequest request)
    {
        int rangeSize = (game.MaxNumber - game.MinNumber) + 1;
        if (request.PicksPerPlay > rangeSize)
        {
            return GeneratePlaysResult.Fail("Nao e possivel gerar numeros unicos nessa quantidade para o intervalo informado.");
        }

        long maxPossible = CombinationMath.BoundedCombination(rangeSize, request.PicksPerPlay, request.PlayCount);
        if (maxPossible < request.PlayCount)
        {
            return GeneratePlaysResult.Fail(
                $"Nao e possivel gerar {request.PlayCount} jogadas unicas. Maximo possivel: {maxPossible}.");
        }

        PlayBatchResult batch = _generator.Generate(game.MinNumber, game.MaxNumber, request.PicksPerPlay, request.PlayCount);

        IReadOnlyList<string> finalPlays = batch.Plays;
        if (game.HasSpecialPick)
        {
            var rng = new Random();
            finalPlays = batch.Plays
                .Select(play =>
                {
                    string pick = string.IsNullOrEmpty(request.SpecialPick)
                        ? game.SpecialPickOptions![rng.Next(game.SpecialPickOptions.Count)]
                        : request.SpecialPick;
                    return $"{play} | {pick}";
                })
                .ToList();
        }

        return GeneratePlaysResult.Success(game.Name, request.PicksPerPlay, finalPlays, batch.Warning);
    }

    private GeneratePlaysResult ExecuteColumnar(LotteryGame game, GeneratePlaysRequest request)
    {
        if (game.ColumnCount <= 0)
        {
            return GeneratePlaysResult.Fail("Modalidade columnar invalida.");
        }

        int rangeSize = (game.MaxNumber - game.MinNumber) + 1;
        if (request.PicksPerPlay > rangeSize)
        {
            return GeneratePlaysResult.Fail("Nao e possivel gerar numeros unicos por coluna para o intervalo informado.");
        }

        long perColumn = CombinationMath.BoundedCombination(rangeSize, request.PicksPerPlay, request.PlayCount);
        long maxPossible = BoundedPower(perColumn, game.ColumnCount, request.PlayCount);
        if (maxPossible < request.PlayCount)
        {
            return GeneratePlaysResult.Fail(
                $"Nao e possivel gerar {request.PlayCount} jogadas unicas. Maximo possivel: {maxPossible}.");
        }

        PlayBatchResult batch = _generator.GenerateColumnar(
            game.MinNumber,
            game.MaxNumber,
            request.PicksPerPlay,
            game.ColumnCount,
            request.PlayCount);

        return GeneratePlaysResult.Success(game.Name, request.PicksPerPlay, batch.Plays, batch.Warning);
    }

    private GeneratePlaysResult ExecuteWithBonus(LotteryGame game, GeneratePlaysRequest request)
    {
        int rangeSize = (game.MaxNumber - game.MinNumber) + 1;
        if (request.PicksPerPlay > rangeSize)
        {
            return GeneratePlaysResult.Fail("Nao e possivel gerar numeros unicos nessa quantidade para o intervalo informado.");
        }

        int bonusPicks = ResolveBonusPicks(game, request.SpecialPick);
        if (bonusPicks < game.BonusMinPicks || bonusPicks > game.BonusMaxPicks)
        {
            return GeneratePlaysResult.Fail(
                $"Quantidade de trevos invalida para {game.Name}. Use de {game.BonusMinPicks} a {game.BonusMaxPicks}.");
        }

        int bonusRange = (game.BonusMaxNumber - game.BonusMinNumber) + 1;
        long mainCombos = CombinationMath.BoundedCombination(rangeSize, request.PicksPerPlay, request.PlayCount);
        long bonusCombos = CombinationMath.BoundedCombination(bonusRange, bonusPicks, request.PlayCount);
        long maxPossible = BoundedMultiply(mainCombos, bonusCombos, request.PlayCount);
        if (maxPossible < request.PlayCount)
        {
            return GeneratePlaysResult.Fail(
                $"Nao e possivel gerar {request.PlayCount} jogadas unicas. Maximo possivel: {maxPossible}.");
        }

        PlayBatchResult batch = _generator.GenerateWithBonus(
            game.MinNumber,
            game.MaxNumber,
            request.PicksPerPlay,
            game.BonusMinNumber,
            game.BonusMaxNumber,
            bonusPicks,
            request.PlayCount);

        return GeneratePlaysResult.Success(game.Name, request.PicksPerPlay, batch.Plays, batch.Warning);
    }

    private static int ResolveBonusPicks(LotteryGame game, string? specialPick)
    {
        if (string.IsNullOrWhiteSpace(specialPick))
        {
            return game.BonusMinPicks;
        }

        return int.TryParse(specialPick, out int value) ? value : game.BonusMinPicks;
    }

    private static long BoundedPower(long value, int exponent, int limit)
    {
        if (value <= 0)
        {
            return 0;
        }

        if (value >= limit)
        {
            return limit;
        }

        long result = 1;
        for (int i = 0; i < exponent; i++)
        {
            if (result > limit / value)
            {
                return limit;
            }

            result *= value;
            if (result >= limit)
            {
                return limit;
            }
        }

        return result;
    }

    private static long BoundedMultiply(long left, long right, int limit)
    {
        if (left <= 0 || right <= 0)
        {
            return 0;
        }

        if (left >= limit || right >= limit)
        {
            return limit;
        }

        if (left > limit / right)
        {
            return limit;
        }

        long product = left * right;
        return product >= limit ? limit : product;
    }
}

/// <summary>
/// Input model for play generation.
/// </summary>
internal sealed class GeneratePlaysRequest
{
    public required string GameId { get; init; }

    public required int PicksPerPlay { get; init; }

    public required int PlayCount { get; init; }

    /// <summary>
    /// Specific special pick value; null means a random option is chosen per play
    /// (or the minimum bonus pick count for bonus-pool games).
    /// </summary>
    public string? SpecialPick { get; init; }
}

/// <summary>
/// Output model for play generation.
/// </summary>
internal sealed class GeneratePlaysResult
{
    private GeneratePlaysResult()
    {
    }

    public bool IsSuccess { get; private set; }

    public string? Error { get; private set; }

    public string? Warning { get; private set; }

    public string? GameName { get; private set; }

    public int PicksPerPlay { get; private set; }

    public IReadOnlyList<string> Plays { get; private set; } = [];

    public static GeneratePlaysResult Fail(string error)
    {
        return new GeneratePlaysResult
        {
            IsSuccess = false,
            Error = error
        };
    }

    public static GeneratePlaysResult Success(string gameName, int picksPerPlay, IReadOnlyList<string> plays, string? warning)
    {
        return new GeneratePlaysResult
        {
            IsSuccess = true,
            GameName = gameName,
            PicksPerPlay = picksPerPlay,
            Plays = plays,
            Warning = warning
        };
    }
}
