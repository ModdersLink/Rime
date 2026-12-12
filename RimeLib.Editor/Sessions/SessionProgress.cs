namespace RimeLib.Editor.Sessions;

/// <summary>
/// How far an open or mount has got. <see cref="Total"/> is 0 when the amount of work is unknown.
/// </summary>
public readonly record struct SessionProgress(string Stage, int Done = 0, int Total = 0);
