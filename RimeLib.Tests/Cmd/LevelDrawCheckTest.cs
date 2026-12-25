using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using fb;
using RimeLib.Cmd;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Toolkit.Authoring;
using Xunit;

namespace RimeLib.Tests.Cmd;

/// <summary>What <see cref="LevelDrawCheck"/> finds wrong with the light of small levels.</summary>
public class LevelDrawCheckTest
{
    private static readonly ImportedExposure s_Source = new(0.08f, 0.1f, 6, 0.5f, new Vector3(0.1f, 0.2f, 0.3f));

    private static List<string> Faults(float p_MiddleGray, ImportedExposure? p_Source)
    {
        DataContainer[] s_Components =
        [
            new OutdoorLightComponentData(),
            new TonemapComponentData { MiddleGray = p_MiddleGray, MinExposure = 0.1f, MaxExposure = 6, ExposureAdjustTime = 0.5f, BloomScale = new Vec3 { x = 0.1f, y = 0.2f, z = 0.3f } },
        ];
        foreach (var s_Component in s_Components)
            s_Component.InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid()));
        var s_Environment = new EbxTypeLibrary().CreatePartition("levels/a/ve", new GUID(Guid.NewGuid()), ((DataContainerId.Guid)s_Components[0].InstanceId).Id, s_Components);
        var s_Game = LevelPortReaderTest.Stub.Of<IEngineMounter>((p_Method, _) => p_Method.Name == nameof(IEngineMounter.GetEngineType) ? EngineType.Frostbite2_0 : null);
        return new LevelDrawCheck(s_Game).Faults([new LevelCheck.Bundle("a", [s_Environment], new Dictionary<string, Func<(byte[], byte[]?)>>())], _ => null, p_Source).ToList();
    }

    [Fact]
    public void AnExposureThatIsNotTheSourcesIsAFault()
    {
        Assert.Empty(Faults(0.08f, s_Source));
        Assert.Empty(Faults(0.22f, null));
        Assert.StartsWith("EXPOSURE", Assert.Single(Faults(0.22f, s_Source)));
    }
}
