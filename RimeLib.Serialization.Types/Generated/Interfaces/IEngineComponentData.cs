///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>EngineComponentData, in Havana, Venice, Warsaw.</summary>
public interface IEngineComponentData : IComponentData
{
	CtrRef<IEngineConfigData> Config { get; set; }
	/// <summary>In Havana, Venice.</summary>
	bool OutputIsEngineInWater { get; set; }
	CtrRef<ISoundAsset> SoundEffect { get; set; }
	CtrRef<ISoundAsset> SurfaceSoundEffect { get; set; }
	bool UseFirstPersonSounds { get; set; }
}
