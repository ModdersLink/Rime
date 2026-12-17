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

/// <summary>JointValidationEntityData, in Warsaw.</summary>
public interface IJointValidationEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	bool DisableValidation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	string JointName { get; set; }
	/// <summary>In Warsaw.</summary>
	float Joint_X { get; set; }
	/// <summary>In Warsaw.</summary>
	float Joint_Y { get; set; }
	/// <summary>In Warsaw.</summary>
	float Joint_Z { get; set; }
	/// <summary>In Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Warsaw.</summary>
	float Tick { get; set; }
	/// <summary>In Warsaw.</summary>
	float Tolerance { get; set; }
}
