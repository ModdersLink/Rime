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

/// <summary>AreaQueryEntityData, in Warsaw.</summary>
public interface IAreaQueryEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	LinearTransform GeometryTransform { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OnlyQueryIfOnDifferentTeams { get; set; }
	/// <summary>In Warsaw.</summary>
	bool QueryUsingExtraPlayerInDoublePlayerEvent { get; set; }
	/// <summary>In Warsaw.</summary>
	float Radius { get; set; }
	/// <summary>In Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseCharacterEntity { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseRadiusWithGeometryTransform { get; set; }
}
