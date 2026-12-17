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

/// <summary>AeroDynamicPhysicsData, in Havana, Venice, Warsaw.</summary>
public interface IAeroDynamicPhysicsData : IDataContainer
{
	Vec3 BodyDrag { get; set; }
	Vec3 BodyDragOffsetXY { get; set; }
	Vec3 BodyDragOffsetXZ { get; set; }
	Vec3 BodyDragOffsetYZ { get; set; }
}
