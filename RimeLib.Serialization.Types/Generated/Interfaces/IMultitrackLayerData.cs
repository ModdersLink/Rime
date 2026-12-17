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

/// <summary>MultitrackLayerData, in Havana.</summary>
public interface IMultitrackLayerData : IDataContainer
{
	/// <summary>In Havana.</summary>
	List<float> Amplitudes { get; set; }
	/// <summary>In Havana.</summary>
	float MaxValue { get; set; }
	/// <summary>In Havana.</summary>
	float MinValue { get; set; }
}
