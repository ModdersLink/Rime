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

/// <summary>ActivateMixerNodeData, in Havana.</summary>
public interface IActivateMixerNodeData : IVuMeterNodeData
{
	/// <summary>In Havana.</summary>
	float ActivationThreshold { get; set; }
	/// <summary>In Havana.</summary>
	ActivateMixerCondition Condition { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Mixer { get; set; }
}
