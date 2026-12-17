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

/// <summary>RetargetTransformEntityData, in Havana, Warsaw.</summary>
public interface IRetargetTransformEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool ApplyOwnerTransform { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> ComponentName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	bool PassClientTranformImmediately { get; set; }
	/// <summary>In Havana.</summary>
	UpdatePass ServerUpdatePass { get; set; }
}
