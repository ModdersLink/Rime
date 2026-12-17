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

/// <summary>RspPresetSettingConstraints, in Havana.</summary>
public interface IRspPresetSettingConstraints : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	List<IRspPresetSettingRangeOverride> ConstrainingSettings { get; set; }
	/// <summary>In Havana.</summary>
	string OutOfRangeErrorDescText { get; set; }
	/// <summary>In Havana.</summary>
	string OutOfRangeErrorHeaderText { get; set; }
	/// <summary>In Havana.</summary>
	IRspPresetSettingRangeOverride SettingRange { get; set; }
	/// <summary>In Havana.</summary>
	short StepSize { get; set; }
}
