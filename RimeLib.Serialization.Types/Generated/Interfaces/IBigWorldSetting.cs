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

/// <summary>BigWorldSetting, in Havana, Venice, Warsaw.</summary>
public interface IBigWorldSetting : IDataContainer
{
	float MaxDelayTimeInMinutes { get; set; }
	int MaxDistance { get; set; }
	float MinDelayTimeInMinutes { get; set; }
	int MinDistance { get; set; }
	CtrRef<ISoundAsset> Sound { get; set; }
}
