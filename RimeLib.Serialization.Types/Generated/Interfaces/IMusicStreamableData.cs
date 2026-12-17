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

/// <summary>MusicStreamableData, in Havana, Warsaw.</summary>
public interface IMusicStreamableData : IMusicPlayableData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowRangeFade { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMusicStreamableData> NextPlayable { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> OnNextPlayableOverlay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RangeValue { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ResumePrevious { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Weight { get; set; }
}
