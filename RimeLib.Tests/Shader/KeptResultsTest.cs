using System;
using System.IO;
using System.Linq;
using RimeLib.Shader;
using Xunit;

namespace RimeLib.Tests.Shader;

/// <summary>Results kept on disk: found again by a later run, and made again where the file does not hold them whole.</summary>
public sealed class KeptResultsTest : IDisposable
{
    private readonly string m_Directory = Path.Combine(Path.GetTempPath(), "rime-kept-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(m_Directory))
            Directory.Delete(m_Directory, true);
    }

    private KeptResults Open() => new("test", typeof(KeptResults), m_Directory);

    /// <summary>What a run of its own finds.</summary>
    private byte[] Run(byte p_Input, Func<byte[]> p_Make)
    {
        using var s_Results = Open();
        return s_Results.Get([p_Input], p_Make);
    }

    private static byte[] NotMade() => throw new InvalidOperationException("the kept result was made again");

    private string KeptFile => Directory.GetFiles(m_Directory).Single();

    [Fact]
    public void ALaterRunFindsWhatWasMade()
    {
        Assert.Equal([1, 2, 3], Run(1, () => [1, 2, 3]));
        Assert.Equal([], Run(2, () => []));
        Assert.Equal([1, 2, 3], Run(1, NotMade));
        Assert.Equal([], Run(2, NotMade));
    }

    [Fact]
    public void AResultLeftUnfinishedIsMadeAgainAndTheOnesBeforeStay()
    {
        Run(1, () => [1, 2, 3]);
        Run(2, () => [4, 5, 6]);
        using (var s_File = File.OpenWrite(KeptFile))
            s_File.SetLength(s_File.Length - 1);

        Assert.Equal([7], Run(2, () => [7]));
        Assert.Equal([7], Run(2, NotMade));
        Assert.Equal([1, 2, 3], Run(1, NotMade));
    }

    [Fact]
    public void ADamagedResultIsNotGiven()
    {
        Run(1, () => [1, 2, 3]);
        using (var s_File = File.OpenWrite(KeptFile))
        {
            s_File.Position = s_File.Length - 1;
            s_File.WriteByte(9);
        }

        Assert.Equal([1, 2, 3], Run(1, () => [1, 2, 3]));
    }

    [Fact]
    public void ASecondRunBesideTheFirstReadsWithoutWriting()
    {
        using var s_First = Open();
        s_First.Get([1], () => [1]);
        Assert.Equal([1], Run(1, NotMade));
        Assert.Equal([2], Run(2, () => [2]));
        Assert.Equal([3], s_First.Get([2], () => [3]));
    }

    [Fact]
    public void NothingIsKeptWithoutADirectory()
    {
        using var s_Results = new KeptResults("test", typeof(KeptResults), null);
        Assert.Equal([1], s_Results.Get([1], () => [1]));
        Assert.Equal([2], s_Results.Get([1], () => [2]));
    }

    [Fact]
    public void DeclarationsReadBackAsWritten()
    {
        var s_Declarations = ShaderDeclarations.Of(new() { [1] = [10, 11], [2] = [] },
            new() { [(1, 10)] = [new(0, null), new(null, 3)], [(1, 11)] = [new(2, 1)] }, new() { [10] = [1, 2], [11] = [] }, [(1, 10, 0), (1, 11, null)], 4);
        var s_Read = ShaderDeclarations.Read(new BinaryReader(new MemoryStream(KeptResults.Inputs(s_Declarations.Write))));

        Assert.Equal(s_Declarations.ByShader.ToDictionary(p_P => p_P.Key, p_P => p_P.Value.ToList()), s_Read.ByShader.ToDictionary(p_P => p_P.Key, p_P => p_P.Value.ToList()));
        Assert.Equal(s_Declarations.Methods.ToDictionary(p_P => p_P.Key, p_P => p_P.Value.ToList()), s_Read.Methods.ToDictionary(p_P => p_P.Key, p_P => p_P.Value.ToList()));
        Assert.Equal(s_Declarations.Declarations, s_Read.Declarations);
        Assert.Equal(s_Declarations.Lightmapped, s_Read.Lightmapped);
        Assert.True(s_Read.DrawsLightmapped(1, 10, 0) && !s_Read.DrawsLightmapped(1, 10, 1) && s_Read.DrawsLightmapped(1, 10, null));
        Assert.Equal(4, s_Read.StateHashMismatches);
    }
}
