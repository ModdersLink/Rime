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

/// <summary>MinimapViewModEntityData, in Havana.</summary>
public interface IMinimapViewModEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	MinimapViewContext Context { get; set; }
	/// <summary>In Havana.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 Offset { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 PanBoundsMargins { get; set; }
	/// <summary>In Havana.</summary>
	bool PanBoundsUnionWithOriginalView { get; set; }
	/// <summary>In Havana.</summary>
	int Priority { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	float Scale { get; set; }
	/// <summary>In Havana.</summary>
	TeamId Team { get; set; }
	/// <summary>In Havana.</summary>
	float Width { get; set; }
}
