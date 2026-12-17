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

/// <summary>SettingConfig, in Havana, Venice, Warsaw.</summary>
public interface ISettingConfig : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	uint CategoryId { get; set; }
	/// <summary>In Venice.</summary>
	uint Default { get; set; }
	string DescSid { get; set; }
	string Key { get; set; }
	/// <summary>In Venice.</summary>
	uint Max { get; set; }
	/// <summary>In Venice.</summary>
	uint Min { get; set; }
	string NameSid { get; set; }
	/// <summary>In Venice.</summary>
	bool Ranked { get; set; }
}
