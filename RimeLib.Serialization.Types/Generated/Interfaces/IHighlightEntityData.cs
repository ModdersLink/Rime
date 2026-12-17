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

/// <summary>HighlightEntityData, in Warsaw.</summary>
public interface IHighlightEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	byte Alpha { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec2 BottomRight { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 Color { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec2 TopLeft { get; set; }
}
