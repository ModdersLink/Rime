using System.Linq;
using fb;
using RimeLib.Audio;
using RimeLib.Audio.EA.Audio;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Tests.Modding;
using RimeLib.Toolkit.Authoring;
using RimeLib.Toolkit.Frostbite2_0.Authoring;
using Xunit;

namespace RimeLib.Tests.Audio;

public class SoundWaveTest
{
    private const string c_Name = "Sound/Test/Horn_Wave";

    private static Recording Tone(int p_Length, short p_Step) =>
        new(1, 48000, Enumerable.Range(0, p_Length).Select(p_I => (short)(p_I * p_Step)).ToArray());

    [Fact]
    public void AWaveHoldsItsRecordingsAndLoops()
    {
        var s_Looping = Tone(3000, 3) with { Loop = (1000, 2000) };
        var s_Data = new SoundPatches().CreateWave(null, c_Name, [s_Looping, s_Looping.WithChannels(2)]);

        using var s_Reader = new EbxReader();
        var s_Partition = s_Reader.ParsePartition(s_Data.Partition.Name, new ChangeEntryTest.BytesVariant(s_Data.Partition.Data));
        var s_Wave = Assert.IsType<SoundWaveAsset>(s_Partition.PrimaryInstanceCtr);
        Assert.Equal((c_Name, RimeLib.Frostbite.Utils.HashQuick(c_Name), 2), (s_Wave.Name, s_Wave.NameHash, (int)s_Wave.ChannelCount));
        Assert.Equal(AssetIds.Reference(s_Data.Chunk.Id), Assert.Single(s_Wave.Chunks).ChunkId);

        Assert.Equal(2, s_Wave.Variations.Count);
        foreach (var s_Reference in s_Wave.Variations)
        {
            var s_Variation = Assert.IsType<SoundWaveVariation>(s_Partition.FindInstance(s_Reference.InstanceId));
            Assert.Equal((1, 1), ((int)s_Variation.FirstLoopSegmentIndex, (int)s_Variation.LastLoopSegmentIndex));
            var s_Parts = s_Variation.Segments.Select(p_S => SoundSegment.Decode(s_Data.Chunk.Data[(int)p_S.SamplesOffset..])).ToList();
            Assert.Equal(new[] { 1000, 1000, 1000 }, s_Parts.Select(p_P => p_P.Length));
            Assert.Equal(s_Looping.WithChannels(2).Samples, s_Parts.SelectMany(p_P => p_P.Samples));
        }
    }

    [Fact]
    public void OnlyTheChunkFollowsFromTheRecording()
    {
        var s_First = new SoundPatches().CreateWave(null, c_Name, [Tone(500, 3)]);
        var s_Second = new SoundPatches().CreateWave(null, c_Name, [Tone(500, 4)]);

        Assert.Equal(s_First.Wave, s_Second.Wave);
        Assert.NotEqual(s_First.Chunk.Id, s_Second.Chunk.Id);
        Assert.Equal(s_First.Chunk.Id, new SoundPatches().CreateWave(null, c_Name, [Tone(500, 3)]).Chunk.Id);
    }

    [Fact]
    public void RefusesRecordingsOfWhichOnlySomeLoop()
    {
        Assert.Throws<BuildException>(() => new SoundPatches().CreateWave(null, c_Name, [Tone(500, 3), Tone(500, 3) with { Loop = (0, 500) }]));
    }
}
