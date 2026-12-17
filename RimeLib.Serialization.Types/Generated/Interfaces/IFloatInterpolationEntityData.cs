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

/// <summary>FloatInterpolationEntityData, in Havana.</summary>
public interface IFloatInterpolationEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float Duration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	int NumInputs { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	UpdatePass UpdatePass { get; set; }
}
