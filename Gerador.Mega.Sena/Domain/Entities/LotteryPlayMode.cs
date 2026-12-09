namespace Gerador.Mega.Sena.Domain.Entities;

/// <summary>
/// Defines how plays are generated for a lottery modality.
/// </summary>
internal enum LotteryPlayMode
{
    /// <summary>Classic pick-N-from-range modality.</summary>
    Standard = 0,

    /// <summary>Independent columns (e.g. Super Sete).</summary>
    Columnar = 1,

    /// <summary>Main number pool plus a bonus pool (e.g. +Milionária trevos).</summary>
    WithBonusPool = 2
}
