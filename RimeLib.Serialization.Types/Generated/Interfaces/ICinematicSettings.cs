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

/// <summary>CinematicSettings, in Havana.</summary>
public interface ICinematicSettings : IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	List<int> ButAllowInput { get; set; }
	/// <summary>In Havana.</summary>
	bool RequestDisableScreenEffects { get; set; }
	/// <summary>In Havana.</summary>
	bool RequestHideHud { get; set; }
	/// <summary>In Havana.</summary>
	bool RequestHideLocalPlayer { get; set; }
	/// <summary>In Havana.</summary>
	bool RestrictInputs { get; set; }
}
