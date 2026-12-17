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

/// <summary>SettingEntityData, in Havana, Venice, Warsaw.</summary>
public interface ISettingEntityData : IEntityData
{
	string BoolSettingName { get; set; }
	string FloatSettingName { get; set; }
	string IntSettingName { get; set; }
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	string UintSettingName { get; set; }
}
