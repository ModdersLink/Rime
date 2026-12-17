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

/// <summary>ServerInfoSetting, in Havana, Venice, Warsaw.</summary>
public interface IServerInfoSetting : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	List<IServerInfoEnumValue> EnumValues { get; set; }
	bool IsBool { get; set; }
	/// <summary>In Havana.</summary>
	bool IsEnum { get; set; }
	string Key { get; set; }
	string Name { get; set; }
}
