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

/// <summary>EmitterSystemComponent, in Havana, Warsaw.</summary>
public interface IEmitterSystemComponent : ISubWorldDataComponent
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IEmitterExclusionVolumeBoundingSphereSoA> ExclusionVolumeBoundingSpheres { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IEmitterExclusionVolume> ExclusionVolumes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ExclusionVolumesCount { get; set; }
}
