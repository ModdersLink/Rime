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

/// <summary>FollowObjectEntityData, in Warsaw.</summary>
public interface IFollowObjectEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	bool LocalOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 Offset { get; set; }
	/// <summary>In Warsaw.</summary>
	float Radius { get; set; }
	/// <summary>In Warsaw.</summary>
	LinearTransform TargetTransform { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UsePathFinding { get; set; }
}
