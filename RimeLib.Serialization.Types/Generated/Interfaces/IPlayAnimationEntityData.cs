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

/// <summary>PlayAnimationEntityData, in Havana, Warsaw.</summary>
public interface IPlayAnimationEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	float AlignValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPlayAnimationData> Animation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform EntitySpace0 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform EntitySpace1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform EntitySpace2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform EntitySpace3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform EntitySpace4 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ExternalTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LifeTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Replicated { get; set; }
}
