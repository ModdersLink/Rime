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

/// <summary>PropertyCastEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPropertyCastEntityData : IEntityData
{
	bool BoolValue { get; set; }
	float FloatValue { get; set; }
	int IntValue { get; set; }
	/// <summary>In Havana.</summary>
	int Precision { get; set; }
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string StringValue { get; set; }
}
