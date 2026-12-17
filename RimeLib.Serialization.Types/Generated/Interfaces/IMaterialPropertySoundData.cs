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

/// <summary>MaterialPropertySoundData, in Havana, Venice, Warsaw.</summary>
public interface IMaterialPropertySoundData : IPhysicsMaterialRelationPropertyData
{
	CtrRef<ISoundAsset> ImpactSound { get; set; }
	float MaterialSoundId { get; set; }
	/// <summary>In Havana.</summary>
	float MaterialVehicleTireSoundId { get; set; }
	float ScrapeLength { get; set; }
	CtrRef<ISoundAsset> ScrapeSound { get; set; }
	float Softness { get; set; }
	CtrRef<IMaterialSoldierSoundSettings> SoldierSettings { get; set; }
}
