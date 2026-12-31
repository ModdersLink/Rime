namespace RimeLib.Content.Frostbite2016_4.Frostbite.Cas;

/// <summary>Where data is stored: a cas file and the range in it.</summary>
public readonly record struct CasLocation(string Path, uint Offset, uint Size);
