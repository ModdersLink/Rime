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

/// <summary>DynamicExclusionVolumeData, in Havana.</summary>
public interface IDynamicExclusionVolumeData : IProcessorData
{
	/// <summary>In Havana.</summary>
	bool KillOnExclusion { get; set; }
	/// <summary>In Havana.</summary>
	float StartFadeDistance { get; set; }
}
