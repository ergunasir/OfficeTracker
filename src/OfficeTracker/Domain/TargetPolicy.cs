namespace OfficeTracker.Domain;

public static class TargetPolicy
{
    /// <summary>
    /// Rounds an exact target to whole days: up, unless the fraction is below the tolerance.
    /// </summary>
    /// <param name="exactTarget">The base days multiplied by the office ratio.</param>
    /// <param name="tolerance">Fractions below this value are rounded down.</param>
    /// <returns>The number of office days to aim for.</returns>
    public static int RoundTarget(decimal exactTarget, decimal tolerance)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(exactTarget);
        ArgumentOutOfRangeException.ThrowIfNegative(tolerance);

        var whole = decimal.Floor(exactTarget);
        var fraction = exactTarget - whole;

        return fraction == 0m || fraction < tolerance ? (int)whole : (int)whole + 1;
    }
}
