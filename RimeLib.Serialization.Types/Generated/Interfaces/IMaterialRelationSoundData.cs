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

/// <summary>MaterialRelationSoundData, in Havana, Venice, Warsaw.</summary>
public interface IMaterialRelationSoundData : IPhysicsMaterialRelationPropertyData
{
	CtrRef<ISoundAsset> ImpactSound { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAudioGraphEvent> ImpactSoundEvent { get; set; }
	float ScrapeLength { get; set; }
	CtrRef<ISoundAsset> ScrapeSound { get; set; }
}
