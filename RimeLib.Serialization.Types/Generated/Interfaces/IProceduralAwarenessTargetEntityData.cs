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

/// <summary>ProceduralAwarenessTargetEntityData, in Warsaw.</summary>
public interface IProceduralAwarenessTargetEntityData : ISpatialEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	float DartRadius { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	float Importance { get; set; }
	/// <summary>In Warsaw.</summary>
	float ImportanceMultiplier { get; set; }
	/// <summary>In Warsaw.</summary>
	float LookAtTime { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 PositionOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Realm Realm { get; set; }
}
