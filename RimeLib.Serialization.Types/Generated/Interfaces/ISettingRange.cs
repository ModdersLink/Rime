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

/// <summary>SettingRange, in Havana, Warsaw.</summary>
public interface ISettingRange : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string Key { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint Max { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint Min { get; set; }
}
