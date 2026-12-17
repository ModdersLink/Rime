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

/// <summary>RspPresetSettingRangeOverride, in Havana.</summary>
public interface IRspPresetSettingRangeOverride : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	string Key { get; set; }
	/// <summary>In Havana.</summary>
	short Max { get; set; }
	/// <summary>In Havana.</summary>
	short Min { get; set; }
}
