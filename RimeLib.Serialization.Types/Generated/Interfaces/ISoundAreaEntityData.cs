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

/// <summary>SoundAreaEntityData, in Havana, Venice, Warsaw.</summary>
public interface ISoundAreaEntityData : IEntityData
{
	CtrRef<IBigWorldSettingsAsset> BigWorld { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableOnCreation { get; set; }
	FadeCurveType FadeCurve { get; set; }
	float FadeWidth { get; set; }
	/// <summary>In Havana.</summary>
	bool NoVerticalFade { get; set; }
	float ProximityMultiplier { get; set; }
	CtrRef<ISoundAsset> Sound { get; set; }
}
