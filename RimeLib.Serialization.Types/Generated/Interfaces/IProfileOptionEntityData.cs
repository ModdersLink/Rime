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

/// <summary>ProfileOptionEntityData, in Havana, Warsaw.</summary>
public interface IProfileOptionEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool BoolSettingDefaultValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string BoolSettingName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FloatSettingDefaultValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string FloatSettingName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int IntSettingDefaultValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string IntSettingName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ProfileOptionsType OptionType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
}
