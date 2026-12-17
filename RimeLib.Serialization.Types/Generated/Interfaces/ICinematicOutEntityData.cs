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

/// <summary>CinematicOutEntityData, in Havana.</summary>
public interface ICinematicOutEntityData : ICinematicCommonEntityData
{
	/// <summary>In Havana.</summary>
	List<int> FrameEvents { get; set; }
	/// <summary>In Havana.</summary>
	List<float> ShotEvents { get; set; }
}
