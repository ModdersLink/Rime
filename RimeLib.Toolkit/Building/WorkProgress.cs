namespace RimeLib.Toolkit.Building;

/// <summary>Tells the caller of a long command how far it is.</summary>
/// <param name="p_Report">Gets the share that is done, from 0 to 1, and what is being done; null when nobody asked.</param>
/// <param name="p_From">The share at which this part of the work begins, and that at which it ends.</param>
public sealed class WorkProgress(Action<double, string>? p_Report, double p_From = 0, double p_To = 1)
{
    public static WorkProgress None { get; } = new(null);

    /// <param name="p_Share">How much of this part is done, from 0 to 1.</param>
    /// <param name="p_Step">What is being done, for a person to read.</param>
    public void Report(double p_Share, string p_Step) => p_Report?.Invoke(At(p_Share), p_Step);

    /// <summary>What the part between two shares of this one reports to.</summary>
    public WorkProgress Part(double p_Start, double p_End) => new(p_Report, At(p_Start), At(p_End));

    private double At(double p_Share) => p_From + (p_To - p_From) * System.Math.Clamp(p_Share, 0, 1);
}
