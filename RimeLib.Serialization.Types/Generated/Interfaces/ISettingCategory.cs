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

/// <summary>SettingCategory, in Warsaw.</summary>
public interface ISettingCategory : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint CategoryId { get; set; }
	/// <summary>In Warsaw.</summary>
	string NameSid { get; set; }
}
