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

/// <summary>EntryInputActionMapsData, in Havana, Venice, Warsaw.</summary>
public interface IEntryInputActionMapsData : IAsset
{
	int ActionMapSettingsScheme { get; set; }
	InputActionMapSlot DefaultInputActionMap { get; set; }
	/// <summary>In Havana.</summary>
	uint HiddenID { get; set; }
	RefArray<IEntryInputActionMapData> InputActionMaps { get; set; }
}
