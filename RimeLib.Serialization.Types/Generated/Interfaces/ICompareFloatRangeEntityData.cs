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

/// <summary>CompareFloatRangeEntityData, in Havana, Warsaw.</summary>
public interface ICompareFloatRangeEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Max { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Min { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TriggerOnPropertyChange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TriggerOnStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Value { get; set; }
}
