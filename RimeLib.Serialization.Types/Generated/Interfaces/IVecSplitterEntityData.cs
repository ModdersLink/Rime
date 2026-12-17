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

/// <summary>VecSplitterEntityData, in Havana, Venice, Warsaw.</summary>
public interface IVecSplitterEntityData : IEntityData
{
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 Vec2 { get; set; }
	Vec3 Vec3 { get; set; }
	Vec4 Vec4 { get; set; }
}
