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

/// <summary>FloatRangeConverterEntityData, in Havana, Warsaw.</summary>
public interface IFloatRangeConverterEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool Clamp { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FireEventsOnInit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IgnoreAboveRangeCheck { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InputValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Invert { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OutEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OutStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
}
