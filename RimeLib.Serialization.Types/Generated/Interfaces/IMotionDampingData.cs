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

/// <summary>MotionDampingData, in Havana, Venice, Warsaw.</summary>
public interface IMotionDampingData : IDataContainer
{
	float Linear { get; set; }
	Vec3 LinearModifier { get; set; }
	float Pitch { get; set; }
	float Roll { get; set; }
	float Yaw { get; set; }
}
