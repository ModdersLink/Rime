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

/// <summary>TransformBuilderEntityData, in Havana, Warsaw.</summary>
public interface ITransformBuilderEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 Forward { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsWorldSpace { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 Left { get; set; }
	/// <summary>In Havana.</summary>
	bool MakeOrthoNormal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 Trans { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 Up { get; set; }
}
